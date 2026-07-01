using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PhotoGalleryApp.Models;

namespace PhotoGalleryApp.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await context.Database.MigrateAsync();

            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (!await roleManager.RoleExistsAsync("Registered"))
            {
                await roleManager.CreateAsync(new IdentityRole("Registered"));
            }

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            var adminEmail = "admin@photogallery.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var freePackage = await context.Packages.FirstAsync(p => p.Name == "GOLD");

                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    DisplayName = "Administrator",
                    CurrentPackageId = freePackage.Id,
                    UsedStorageBytes = 0
                };

                var result = await userManager.CreateAsync(adminUser, "Admin123!");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
            else
            {
                if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            if (!context.Packages.Any())
            {
                context.Packages.AddRange(
                    new Package
                    {
                        Name = "FREE",
                        Price = 0,
                        DailyUploadLimit = 5,
                        MaxPhotoSizeBytes = 2 * 1024 * 1024,
                        MaxStorageBytes = 100 * 1024 * 1024
                    },
                    new Package
                    {
                        Name = "PRO",
                        Price = 9.99m,
                        DailyUploadLimit = 50,
                        MaxPhotoSizeBytes = 10 * 1024 * 1024,
                        MaxStorageBytes = 2L * 1024 * 1024 * 1024
                    },
                    new Package
                    {
                        Name = "GOLD",
                        Price = 19.99m,
                        DailyUploadLimit = 200,
                        MaxPhotoSizeBytes = 25 * 1024 * 1024,
                        MaxStorageBytes = 10L * 1024 * 1024 * 1024
                    }
                );

                await context.SaveChangesAsync();
            }
        }
    }
}