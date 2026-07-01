namespace PhotoGalleryApp.Models
{
    public class Package
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int DailyUploadLimit { get; set; }

        public long MaxPhotoSizeBytes { get; set; }

        public long MaxStorageBytes { get; set; }
    }
}