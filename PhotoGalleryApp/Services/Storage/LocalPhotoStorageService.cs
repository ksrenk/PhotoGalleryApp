using Microsoft.Extensions.Options;

namespace PhotoGalleryApp.Services.Storage
{
    public class LocalPhotoStorageService : IPhotoStorageService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;

        public LocalPhotoStorageService(
            IWebHostEnvironment environment,
            IConfiguration configuration)
        {
            _environment = environment;
            _configuration = configuration;
        }

        public async Task<string> SavePhotoAsync(
            Stream stream,
            string fileName,
            CancellationToken cancellationToken = default)
        {
            var folder = _configuration["Storage:LocalUploadFolder"] ?? "uploads";

            return await SaveAsync(stream, folder, fileName, cancellationToken);
        }

        public async Task<string> SaveThumbnailAsync(
            Stream stream,
            string fileName,
            CancellationToken cancellationToken = default)
        {
            var folder = _configuration["Storage:LocalThumbnailFolder"] ?? "uploads/thumbnails";

            return await SaveAsync(stream, folder, fileName, cancellationToken);
        }

        public Task<Stream> OpenReadAsync(
            string storagePath,
            CancellationToken cancellationToken = default)
        {
            var fullPath = GetFullPath(storagePath);

            Stream stream = File.OpenRead(fullPath);

            return Task.FromResult(stream);
        }

        public Task<bool> ExistsAsync(
            string storagePath,
            CancellationToken cancellationToken = default)
        {
            var fullPath = GetFullPath(storagePath);

            return Task.FromResult(File.Exists(fullPath));
        }

        public Task DeleteAsync(
            string storagePath,
            CancellationToken cancellationToken = default)
        {
            var fullPath = GetFullPath(storagePath);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }

            return Task.CompletedTask;
        }

        private async Task<string> SaveAsync(
            Stream stream,
            string folder,
            string fileName,
            CancellationToken cancellationToken)
        {
            var normalizedFolder = folder
                .Replace("/", Path.DirectorySeparatorChar.ToString())
                .Replace("\\", Path.DirectorySeparatorChar.ToString());

            var fullFolderPath = Path.Combine(_environment.WebRootPath, normalizedFolder);

            Directory.CreateDirectory(fullFolderPath);

            var fullPath = Path.Combine(fullFolderPath, fileName);

            if (stream.CanSeek)
            {
                stream.Position = 0;
            }

            await using var output = new FileStream(fullPath, FileMode.Create);
            await stream.CopyToAsync(output, cancellationToken);

            var publicPath = "/" + folder.Trim('/').Replace("\\", "/") + "/" + fileName;

            return publicPath;
        }

        private string GetFullPath(string storagePath)
        {
            var relativePath = storagePath.TrimStart('/')
                .Replace("/", Path.DirectorySeparatorChar.ToString())
                .Replace("\\", Path.DirectorySeparatorChar.ToString());

            return Path.Combine(_environment.WebRootPath, relativePath);
        }
    }
}