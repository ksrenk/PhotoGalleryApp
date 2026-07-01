namespace PhotoGalleryApp.Services.ImageProcessing
{
    public interface IImageProcessor
    {
        Task<ProcessedImageResult> ProcessUploadAsync(
            IFormFile file,
            ImageProcessingOptions options);

        Task<ProcessedImageResult> ProcessStreamAsync(
            Stream input,
            ImageProcessingOptions options);

        Task<MemoryStream> CreateThumbnailAsync(Stream input);
    }
}