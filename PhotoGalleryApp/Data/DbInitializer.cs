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
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await context.Database.MigrateAsync();

            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (!await roleManager.RoleExistsAsync("Registered"))
            {
                await roleManager.CreateAsync(new IdentityRole("Registered"));
            }

            if (!await context.Packages.AnyAsync())
            {
                context.Packages.AddRange(
                    new Package
                    {
                        Name = "FREE",
                        Price = 0,
                        DailyUploadLimit = 5,
                        MaxPhotoSizeBytes = 2L * 1024 * 1024,
                        MaxStorageBytes = 100L * 1024 * 1024
                    },
                    new Package
                    {
                        Name = "PRO",
                        Price = 9.99m,
                        DailyUploadLimit = 50,
                        MaxPhotoSizeBytes = 10L * 1024 * 1024,
                        MaxStorageBytes = 2L * 1024 * 1024 * 1024
                    },
                    new Package
                    {
                        Name = "GOLD",
                        Price = 19.99m,
                        DailyUploadLimit = 200,
                        MaxPhotoSizeBytes = 25L * 1024 * 1024,
                        MaxStorageBytes = 10L * 1024 * 1024 * 1024
                    }
                );

                await context.SaveChangesAsync();
            }

            var goldPackage = await context.Packages
                .FirstOrDefaultAsync(p => p.Name == "GOLD");

            if (goldPackage == null)
            {
                throw new InvalidOperationException("GOLD package was not seeded correctly.");
            }

            var adminEmail = "admin@photogallery.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    DisplayName = "Administrator",
                    CurrentPackageId = goldPackage.Id,
                    UsedStorageBytes = 0
                };

                var result = await userManager.CreateAsync(adminUser, "Admin123!");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
                else
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to create admin user: {errors}");
                }
            }
            else
            {
                adminUser.CurrentPackageId = goldPackage.Id;

                await userManager.UpdateAsync(adminUser);

                if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }
    }
}