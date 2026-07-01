using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PhotoGalleryApp.Data;
using PhotoGalleryApp.Models;

namespace PhotoGalleryApp.Tests.Integration
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        private readonly SqliteConnection _connection = new("DataSource=:memory:");

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureAppConfiguration((context, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Authentication:Google:ClientId"] = "test-google-client-id",
                    ["Authentication:Google:ClientSecret"] = "test-google-client-secret",
                    ["Authentication:GitHub:ClientId"] = "test-github-client-id",
                    ["Authentication:GitHub:ClientSecret"] = "test-github-client-secret"
                });
            });

            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<ApplicationDbContext>>();

                _connection.Open();

                services.AddDbContext<ApplicationDbContext>(options =>
                {
                    options.UseSqlite(_connection);
                });

                var serviceProvider = services.BuildServiceProvider();

                using var scope = serviceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                context.Database.EnsureDeleted();
                context.Database.EnsureCreated();

                SeedDatabase(context);
            });
        }

        private static void SeedDatabase(ApplicationDbContext context)
        {
            var package = new Package
            {
                Id = 1,
                Name = "FREE",
                Price = 0,
                DailyUploadLimit = 5,
                MaxPhotoSizeBytes = 2 * 1024 * 1024,
                MaxStorageBytes = 100 * 1024 * 1024
            };

            var user = new ApplicationUser
            {
                Id = "user-1",
                UserName = "test@example.com",
                NormalizedUserName = "TEST@EXAMPLE.COM",
                Email = "test@example.com",
                NormalizedEmail = "TEST@EXAMPLE.COM",
                EmailConfirmed = true,
                DisplayName = "Test User",
                CurrentPackageId = package.Id,
                UsedStorageBytes = 0
            };

            var natureTag = new Hashtag
            {
                Id = 1,
                Name = "nature"
            };

            var cityTag = new Hashtag
            {
                Id = 2,
                Name = "city"
            };

            var naturePhoto = new Photo
            {
                Id = 1,
                FileName = "nature.jpg",
                OriginalFileName = "nature.jpg",
                StoragePath = "/uploads/nature.jpg",
                ThumbnailPath = "/uploads/thumbnails/thumb_nature.jpg",
                ContentType = "image/jpeg",
                SizeBytes = 5000,
                Width = 800,
                Height = 600,
                Description = "Beautiful nature photo",
                UploadedAt = DateTime.UtcNow,
                UserId = user.Id
            };

            var cityPhoto = new Photo
            {
                Id = 2,
                FileName = "city.jpg",
                OriginalFileName = "city.jpg",
                StoragePath = "/uploads/city.jpg",
                ThumbnailPath = "/uploads/thumbnails/thumb_city.jpg",
                ContentType = "image/jpeg",
                SizeBytes = 7000,
                Width = 800,
                Height = 600,
                Description = "City skyline photo",
                UploadedAt = DateTime.UtcNow,
                UserId = user.Id
            };

            context.Packages.Add(package);
            context.Users.Add(user);
            context.Hashtags.AddRange(natureTag, cityTag);
            context.Photos.AddRange(naturePhoto, cityPhoto);

            context.PhotoHashtags.AddRange(
                new PhotoHashtag
                {
                    PhotoId = naturePhoto.Id,
                    HashtagId = natureTag.Id
                },
                new PhotoHashtag
                {
                    PhotoId = cityPhoto.Id,
                    HashtagId = cityTag.Id
                });

            context.SaveChanges();
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing)
            {
                _connection.Dispose();
            }
        }
    }
}