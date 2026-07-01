using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhotoGalleryApp.Data;
using PhotoGalleryApp.Models;
using PhotoGalleryApp.Services.Logging;

namespace PhotoGalleryApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IActionLogger _actionLogger;

        public AdminController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IActionLogger actionLogger)
        {
            _context = context;
            _userManager = userManager;
            _actionLogger = actionLogger;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.UserCount = await _context.Users.CountAsync();
            ViewBag.PhotoCount = await _context.Photos.CountAsync();
            ViewBag.PackageCount = await _context.Packages.CountAsync();
            ViewBag.LogCount = await _context.ActionLogs.CountAsync();

            ViewBag.TotalStorage = await _context.Photos
                .SumAsync(p => (long?)p.SizeBytes) ?? 0;

            var latestLogs = await _context.ActionLogs
                .OrderByDescending(l => l.CreatedAt)
                .Take(10)
                .ToListAsync();

            await _actionLogger.LogAsync("Viewed admin dashboard", "Admin");

            return View(latestLogs);
        }

        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users
                .Include(u => u.CurrentPackage)
                .Include(u => u.PendingPackage)
                .OrderBy(u => u.UserName)
                .ToListAsync();

            await _actionLogger.LogAsync("Viewed users list", "ApplicationUser");

            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var user = await _userManager.Users
                .Include(u => u.CurrentPackage)
                .Include(u => u.PendingPackage)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                return NotFound();
            }

            ViewBag.Packages = await _context.Packages
                .OrderBy(p => p.Price)
                .ToListAsync();

            await _actionLogger.LogAsync("Opened user edit page", "ApplicationUser", user.Id);

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(
            string id,
            string displayName,
            int currentPackageId,
            bool makeAdmin)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            var packageExists = await _context.Packages
                .AnyAsync(p => p.Id == currentPackageId);

            if (!packageExists)
            {
                ModelState.AddModelError("", "Selected package does not exist.");
                ViewBag.Packages = await _context.Packages.ToListAsync();
                return View(user);
            }

            user.DisplayName = displayName ?? string.Empty;
            user.CurrentPackageId = currentPackageId;
            user.PendingPackageId = null;
            user.PackageChangeEffectiveDate = null;

            await _userManager.UpdateAsync(user);

            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            if (makeAdmin && !isAdmin)
            {
                await _userManager.AddToRoleAsync(user, "Admin");
            }

            if (!makeAdmin && isAdmin)
            {
                await _userManager.RemoveFromRoleAsync(user, "Admin");
            }

            await _actionLogger.LogAsync(
                "Modified user profile/package",
                "ApplicationUser",
                user.Id);

            TempData["Success"] = "User updated successfully.";

            return RedirectToAction(nameof(Users));
        }

        public async Task<IActionResult> Photos()
        {
            var photos = await _context.Photos
                .Include(p => p.User)
                .Include(p => p.PhotoHashtags)
                    .ThenInclude(ph => ph.Hashtag)
                .OrderByDescending(p => p.UploadedAt)
                .ToListAsync();

            await _actionLogger.LogAsync("Viewed all photos as admin", "Photo");

            return View(photos);
        }

        public async Task<IActionResult> Logs()
        {
            var logs = await _context.ActionLogs
                .OrderByDescending(l => l.CreatedAt)
                .Take(300)
                .ToListAsync();

            await _actionLogger.LogAsync("Viewed action logs", "ActionLog");

            return View(logs);
        }

        public async Task<IActionResult> Statistics()
        {
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalPhotos = await _context.Photos.CountAsync();
            ViewBag.TotalStorage = await _context.Photos
                .SumAsync(p => (long?)p.SizeBytes) ?? 0;

            ViewBag.TotalLogs = await _context.ActionLogs.CountAsync();

            var photosPerUser = await _context.Photos
                .Include(p => p.User)
                .GroupBy(p => new
                {
                    p.UserId,
                    p.User.UserName,
                    p.User.DisplayName
                })
                .Select(g => new UserPhotoStatistic
                {
                    UserId = g.Key.UserId,
                    UserName = g.Key.UserName ?? "Unknown",
                    DisplayName = g.Key.DisplayName,
                    PhotoCount = g.Count(),
                    StorageUsed = g.Sum(p => p.SizeBytes)
                })
                .OrderByDescending(x => x.PhotoCount)
                .ToListAsync();

            await _actionLogger.LogAsync("Viewed statistics", "Statistics");

            return View(photosPerUser);
        }

        public async Task<IActionResult> Packages()
        {
            var packages = await _context.Packages
                .OrderBy(p => p.Price)
                .ToListAsync();

            await _actionLogger.LogAsync("Viewed packages as admin", "Package");

            return View(packages);
        }
    }

    public class UserPhotoStatistic
    {
        public string UserId { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public int PhotoCount { get; set; }

        public long StorageUsed { get; set; }
    }
}