namespace PhotoGalleryApp.Services.Storage
{
    public class CloudPhotoStorageService : IPhotoStorageService
    {
        public Task<string> SavePhotoAsync(
            Stream stream,
            string fileName,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException(
                "Cloud storage is not implemented yet.");
        }

        public Task<string> SaveThumbnailAsync(
            Stream stream,
            string fileName,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException(
                "Cloud storage is not implemented yet.");
        }

        public Task<Stream> OpenReadAsync(
            string storagePath,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException(
                "Cloud storage is not implemented yet.");
        }

        public Task<bool> ExistsAsync(
            string storagePath,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException(
                "Cloud storage is not implemented yet.");
        }

        public Task DeleteAsync(
            string storagePath,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException(
                "Cloud storage is not implemented yet.");
        }
    }
}