namespace PhotoGalleryApp.Services.Storage
{
    public interface IPhotoStorageService
    {
        Task<string> SavePhotoAsync(
            Stream stream,
            string fileName,
            CancellationToken cancellationToken = default);

        Task<string> SaveThumbnailAsync(
            Stream stream,
            string fileName,
            CancellationToken cancellationToken = default);

        Task<Stream> OpenReadAsync(
            string storagePath,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(
            string storagePath,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(
            string storagePath,
            CancellationToken cancellationToken = default);
    }
}