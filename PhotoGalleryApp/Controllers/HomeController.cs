using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhotoGalleryApp.Data;

namespace PhotoGalleryApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var latestPhotos = await _context.Photos
                .Include(p => p.User)
                .Include(p => p.PhotoHashtags)
                    .ThenInclude(ph => ph.Hashtag)
                .OrderByDescending(p => p.UploadedAt)
                .Take(10)
                .ToListAsync();

            return View(latestPhotos);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}