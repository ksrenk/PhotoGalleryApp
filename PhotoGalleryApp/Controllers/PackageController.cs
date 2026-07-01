using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhotoGalleryApp.Data;
using PhotoGalleryApp.Models;
using PhotoGalleryApp.Services.Logging;

namespace PhotoGalleryApp.Controllers
{
    [Authorize]
    public class PackageController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IActionLogger _actionLogger;

        public PackageController(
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
            var user = await _userManager.Users
                .Include(u => u.CurrentPackage)
                .Include(u => u.PendingPackage)
                .FirstOrDefaultAsync(u => u.UserName == User.Identity!.Name);

            if (user == null)
            {
                return Unauthorized();
            }

            await ApplyPendingPackageIfNeeded(user);

            await _actionLogger.LogAsync(
                "Viewed package usage",
                "Package",
                user.CurrentPackageId.ToString());

            var packages = await _context.Packages.ToListAsync();

            ViewBag.Packages = packages;

            return View(user);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePackage(int packageId)
        {
            var user = await _userManager.Users
                .Include(u => u.CurrentPackage)
                .FirstOrDefaultAsync(u => u.UserName == User.Identity!.Name);

            if (user == null)
            {
                return Unauthorized();
            }

            await ApplyPendingPackageIfNeeded(user);

            var selectedPackage = await _context.Packages.FindAsync(packageId);

            if (selectedPackage == null)
            {
                TempData["Error"] = "Selected package does not exist.";
                return RedirectToAction(nameof(Index));
            }

            if (selectedPackage.Id == user.CurrentPackageId)
            {
                TempData["Error"] = "You already use this package.";
                return RedirectToAction(nameof(Index));
            }

            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            if (user.LastPackageChangeRequestDate == today)
            {
                TempData["Error"] = "You can change your package only once per day.";
                return RedirectToAction(nameof(Index));
            }

            user.PendingPackageId = selectedPackage.Id;
            user.PackageChangeEffectiveDate = today.AddDays(1);
            user.LastPackageChangeRequestDate = today;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            await _actionLogger.LogAsync(
                $"Requested package change to {selectedPackage.Name}",
                "Package",
                selectedPackage.Id.ToString());

            TempData["Success"] = $"Package change requested. {selectedPackage.Name} will be active tomorrow.";

            return RedirectToAction(nameof(Index));
        }

        private async Task ApplyPendingPackageIfNeeded(ApplicationUser user)
        {
            if (user.PendingPackageId == null || user.PackageChangeEffectiveDate == null)
            {
                return;
            }

            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            if (user.PackageChangeEffectiveDate <= today)
            {
                var oldPackageId = user.CurrentPackageId;
                var newPackageId = user.PendingPackageId.Value;

                user.CurrentPackageId = newPackageId;
                user.PendingPackageId = null;
                user.PackageChangeEffectiveDate = null;

                _context.Users.Update(user);
                await _context.SaveChangesAsync();

                await _actionLogger.LogAsync(
                    $"Package change applied from package {oldPackageId} to package {newPackageId}",
                    "Package",
                    newPackageId.ToString());
            }
        }

    }
}