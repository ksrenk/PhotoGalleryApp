using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhotoGalleryApp.Data;
using PhotoGalleryApp.Filters;
using PhotoGalleryApp.Models;
using PhotoGalleryApp.Services.Hashtags;
using PhotoGalleryApp.Services.ImageProcessing;
using PhotoGalleryApp.Services.Logging;
using PhotoGalleryApp.Services.Metrics;
using PhotoGalleryApp.Services.Packages;
using PhotoGalleryApp.Services.Photos;
using PhotoGalleryApp.Services.Storage;
using System.Diagnostics;

namespace PhotoGalleryApp.Controllers
{
    public class PhotoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;
        private readonly IImageProcessor _imageProcessor;
        private readonly IActionLogger _actionLogger;
        private readonly IPhotoStorageService _photoStorageService;
        private readonly IAppMetrics _appMetrics;
        private readonly IPhotoAuthorizationService _photoAuthorizationService;

        public PhotoController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment environment,
            IImageProcessor imageProcessor,
            IActionLogger actionLogger,
            IPhotoStorageService photoStorageService,
            IAppMetrics appMetrics,
            IPhotoAuthorizationService photoAuthorizationService)
        {
            _context = context;
            _userManager = userManager;
            _environment = environment;
            _imageProcessor = imageProcessor;
            _actionLogger = actionLogger;
            _photoStorageService = photoStorageService;
            _appMetrics = appMetrics;
            _photoAuthorizationService = photoAuthorizationService;
        }

        [MeasureExecutionTime]
        public async Task<IActionResult> Index()
        {
            var photos = await _context.Photos
                .Include(p => p.User)
                .Include(p => p.PhotoHashtags)
                    .ThenInclude(ph => ph.Hashtag)
                .OrderByDescending(p => p.UploadedAt)
                .Take(10)
                .ToListAsync();

            return View(photos);
        }

        [MeasureExecutionTime]
        public async Task<IActionResult> Details(int id)
        {
            var photo = await _context.Photos
                .Include(p => p.User)
                .Include(p => p.PhotoHashtags)
                    .ThenInclude(ph => ph.Hashtag)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (photo == null)
            {
                return NotFound();
            }

            await _actionLogger.LogAsync("Viewed photo details", "Photo", photo.Id.ToString());

            return View(photo);
        }

        [HttpGet]
        [MeasureExecutionTime]
        public async Task<IActionResult> Search(
            string? hashtag,
            string? author,
            DateTime? from,
            DateTime? to,
            long? minSize,
            long? maxSize)
        {
            var query = _context.Photos
                .Include(p => p.User)
                .Include(p => p.PhotoHashtags)
                    .ThenInclude(ph => ph.Hashtag)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(hashtag))
            {
                var normalizedHashtag = hashtag.Trim().TrimStart('#').ToLower();

                query = query.Where(p =>
                    p.PhotoHashtags.Any(ph => ph.Hashtag.Name.Contains(normalizedHashtag)));
            }

            if (!string.IsNullOrWhiteSpace(author))
            {
                query = query.Where(p =>
                    p.User.UserName != null &&
                    p.User.UserName.Contains(author));
            }

            if (from.HasValue)
            {
                query = query.Where(p => p.UploadedAt >= from.Value);
            }

            if (to.HasValue)
            {
                query = query.Where(p => p.UploadedAt <= to.Value);
            }

            if (minSize.HasValue)
            {
                query = query.Where(p => p.SizeBytes >= minSize.Value);
            }

            if (maxSize.HasValue)
            {
                query = query.Where(p => p.SizeBytes <= maxSize.Value);
            }

            var photos = await query
                .OrderByDescending(p => p.UploadedAt)
                .ToListAsync();

            _appMetrics.IncrementPhotoSearches();

            await _actionLogger.LogAsync("Searched photos", "Photo");

            return View(photos);
        }

        [Authorize]
        [HttpGet]
        [LogAction("Opened upload page", "Photo")]
        public IActionResult Upload()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [MeasureExecutionTime]
        public async Task<IActionResult> Upload(
            IFormFile file,
            string description,
            string hashtags,
            int? resizeWidth,
            int? resizeHeight,
            string outputFormat)
        {
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("", "Please choose a photo.");
                return View();
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var package = await _context.Packages
                .FirstOrDefaultAsync(p => p.Id == user.CurrentPackageId);

            if (package == null)
            {
                ModelState.AddModelError("", "Your package was not found.");
                return View();
            }

            if (file.Length > package.MaxPhotoSizeBytes)
            {
                ModelState.AddModelError("", "The file is too large for your package.");
                return View();
            }

            if (!PackageUsageCalculator.HasEnoughStorage(
                    user.UsedStorageBytes,
                    package.MaxStorageBytes,
                    file.Length))
            {
                ModelState.AddModelError("", "You have exceeded your storage limit.");
                return View();
            }

            var today = DateTime.UtcNow.Date;

            var uploadsToday = await _context.Photos
                .CountAsync(p => p.UserId == user.Id && p.UploadedAt.Date == today);

            if (uploadsToday >= package.DailyUploadLimit)
            {
                ModelState.AddModelError("", "You have reached your daily upload limit.");
                return View();
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".bmp" };

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("", "Only JPG, PNG and BMP images are allowed.");
                return View();
            }

            var stopwatch = Stopwatch.StartNew();

            var processedImage = await _imageProcessor.ProcessUploadAsync(
                file,
                new ImageProcessingOptions
                {
                    ResizeWidth = resizeWidth,
                    ResizeHeight = resizeHeight,
                    OutputFormat = outputFormat ?? "jpg"
                });

            stopwatch.Stop();

            _appMetrics.RecordImageProcessing(stopwatch.ElapsedMilliseconds);

            if (processedImage.SizeBytes > package.MaxPhotoSizeBytes)
            {
                ModelState.AddModelError("", "The processed file is too large for your package.");
                return View();
            }

            if (!PackageUsageCalculator.HasEnoughStorage(
                    user.UsedStorageBytes,
                    package.MaxStorageBytes,
                    processedImage.SizeBytes))
            {
                ModelState.AddModelError("", "You have exceeded your storage limit.");
                return View();
            }

            var uniqueFileName = $"{Guid.NewGuid()}{processedImage.Extension}";

            processedImage.Data.Position = 0;

            var storagePath = await _photoStorageService.SavePhotoAsync(
                processedImage.Data,
                uniqueFileName);

            var thumbnailFileName = $"thumb_{Path.GetFileNameWithoutExtension(uniqueFileName)}.jpg";

            processedImage.Data.Position = 0;

            var thumbnailStream = await _imageProcessor.CreateThumbnailAsync(processedImage.Data);

            var thumbnailPath = await _photoStorageService.SaveThumbnailAsync(
                thumbnailStream,
                thumbnailFileName);

            var photo = new Photo
            {
                FileName = uniqueFileName,
                OriginalFileName = file.FileName,
                StoragePath = storagePath,
                ThumbnailPath = thumbnailPath,
                ContentType = processedImage.ContentType,
                SizeBytes = processedImage.SizeBytes,
                Width = processedImage.Width,
                Height = processedImage.Height,
                Description = description ?? string.Empty,
                UploadedAt = DateTime.UtcNow,
                UserId = user.Id
            };

            AddHashtagsToPhoto(photo, hashtags);

            _context.Photos.Add(photo);

            user.UsedStorageBytes += processedImage.SizeBytes;
            _context.Users.Update(user);

            await _context.SaveChangesAsync();

            await _actionLogger.LogAsync("Uploaded photo", "Photo", photo.Id.ToString());

            _appMetrics.IncrementPhotoUploads();

            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        [HttpGet]
        [LogAction("Opened photo edit page", "Photo")]
        public async Task<IActionResult> Edit(int id)
        {
            var photo = await _context.Photos
                .Include(p => p.PhotoHashtags)
                    .ThenInclude(ph => ph.Hashtag)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (photo == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            var isAdmin = User.IsInRole("Admin");

            if (!_photoAuthorizationService.CanEditOrDelete(photo, userId, isAdmin))
            {
                return Forbid();
            }

            ViewBag.Hashtags = string.Join(", ",
                photo.PhotoHashtags.Select(ph => ph.Hashtag.Name));

            return View(photo);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string description, string hashtags)
        {
            var photo = await _context.Photos
                .Include(p => p.PhotoHashtags)
                    .ThenInclude(ph => ph.Hashtag)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (photo == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            var isAdmin = User.IsInRole("Admin");

            if (!_photoAuthorizationService.CanEditOrDelete(photo, userId, isAdmin))
            {
                return Forbid();
            }

            photo.Description = description ?? string.Empty;

            _context.PhotoHashtags.RemoveRange(photo.PhotoHashtags);
            photo.PhotoHashtags.Clear();

            AddHashtagsToPhoto(photo, hashtags);

            await _context.SaveChangesAsync();

            await _actionLogger.LogAsync("Edited photo", "Photo", photo.Id.ToString());

            return RedirectToAction(nameof(Details), new { id = photo.Id });
        }

        public async Task<IActionResult> DownloadOriginal(int id)
        {
            var photo = await _context.Photos.FindAsync(id);

            if (photo == null)
            {
                return NotFound();
            }

            var exists = await _photoStorageService.ExistsAsync(photo.StoragePath);

            if (!exists)
            {
                return NotFound();
            }

            var stream = await _photoStorageService.OpenReadAsync(photo.StoragePath);

            await _actionLogger.LogAsync(
                "Downloaded original photo",
                "Photo",
                photo.Id.ToString());

            _appMetrics.IncrementPhotoDownloads();

            return File(stream, photo.ContentType, photo.OriginalFileName);
        }

        [HttpGet]
        [LogAction("Opened download with filters page", "Photo")]
        public async Task<IActionResult> DownloadProcessed(int id)
        {
            var photo = await _context.Photos
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (photo == null)
            {
                return NotFound();
            }

            return View(photo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [MeasureExecutionTime]
        public async Task<IActionResult> DownloadProcessed(
            int id,
            int? resizeWidth,
            int? resizeHeight,
            bool sepia,
            bool blur,
            string outputFormat)
        {
            var photo = await _context.Photos.FindAsync(id);

            if (photo == null)
            {
                return NotFound();
            }

            var exists = await _photoStorageService.ExistsAsync(photo.StoragePath);

            if (!exists)
            {
                return NotFound();
            }

            await using var inputStream = await _photoStorageService.OpenReadAsync(photo.StoragePath);

            var stopwatch = Stopwatch.StartNew();

            var processedImage = await _imageProcessor.ProcessStreamAsync(
                inputStream,
                new ImageProcessingOptions
                {
                    ResizeWidth = resizeWidth,
                    ResizeHeight = resizeHeight,
                    Sepia = sepia,
                    Blur = blur,
                    OutputFormat = outputFormat ?? "jpg"
                });

            stopwatch.Stop();

            _appMetrics.RecordImageProcessing(stopwatch.ElapsedMilliseconds);
            _appMetrics.IncrementPhotoDownloads();

            await _actionLogger.LogAsync(
                "Downloaded photo with filters",
                "Photo",
                photo.Id.ToString());

            var originalNameWithoutExtension = Path.GetFileNameWithoutExtension(photo.OriginalFileName);

            var downloadFileName =
                $"{originalNameWithoutExtension}_filtered{processedImage.Extension}";

            processedImage.Data.Position = 0;

            return File(
                processedImage.Data,
                processedImage.ContentType,
                downloadFileName);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var photo = await _context.Photos.FindAsync(id);

            if (photo == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            var isAdmin = User.IsInRole("Admin");

            if (!_photoAuthorizationService.CanEditOrDelete(photo, userId, isAdmin))
            {
                return Forbid();
            }

            await _photoStorageService.DeleteAsync(photo.StoragePath);
            await _photoStorageService.DeleteAsync(photo.ThumbnailPath);

            var owner = await _context.Users.FindAsync(photo.UserId);

            if (owner != null)
            {
                owner.UsedStorageBytes -= photo.SizeBytes;

                if (owner.UsedStorageBytes < 0)
                {
                    owner.UsedStorageBytes = 0;
                }

                _context.Users.Update(owner);
            }

            _context.Photos.Remove(photo);

            await _context.SaveChangesAsync();

            await _actionLogger.LogAsync("Deleted photo", "Photo", id.ToString());

            return RedirectToAction(nameof(Index));
        }

        private void AddHashtagsToPhoto(Photo photo, string? hashtags)
        {
            var hashtagNames = HashtagParser.Parse(hashtags);

            if (!hashtagNames.Any())
            {
                return;
            }

            foreach (var name in hashtagNames)
            {
                var hashtag = _context.Hashtags.FirstOrDefault(h => h.Name == name);

                if (hashtag == null)
                {
                    hashtag = new Hashtag
                    {
                        Name = name
                    };

                    _context.Hashtags.Add(hashtag);
                }

                photo.PhotoHashtags.Add(new PhotoHashtag
                {
                    Photo = photo,
                    Hashtag = hashtag
                });
            }
        }
    }
}