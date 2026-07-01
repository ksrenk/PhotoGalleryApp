using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhotoGalleryApp.Data;
using PhotoGalleryApp.Services.Metrics;

namespace PhotoGalleryApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MetricsController : Controller
    {
        private readonly IAppMetrics _appMetrics;
        private readonly ApplicationDbContext _context;

        public MetricsController(
            IAppMetrics appMetrics,
            ApplicationDbContext context)
        {
            _appMetrics = appMetrics;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var snapshot = _appMetrics.GetSnapshot();

            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalPhotos = await _context.Photos.CountAsync();
            ViewBag.TotalActionLogs = await _context.ActionLogs.CountAsync();

            return View(snapshot);
        }
    }
}