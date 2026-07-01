namespace PhotoGalleryApp.Services.ImageProcessing
{
    public class ProcessedImageResult
    {
        public MemoryStream Data { get; set; } = new();

        public string Extension { get; set; } = ".jpg";

        public string ContentType { get; set; } = "image/jpeg";

        public long SizeBytes => Data.Length;

        public int Width { get; set; }

        public int Height { get; set; }
    }
}