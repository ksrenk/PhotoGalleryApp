namespace PhotoGalleryApp.Services.ImageProcessing
{
    public class ImageProcessingOptions
    {
        public int? ResizeWidth { get; set; }

        public int? ResizeHeight { get; set; }

        public string OutputFormat { get; set; } = "jpg";

        public bool Sepia { get; set; }

        public bool Blur { get; set; }
    }
}