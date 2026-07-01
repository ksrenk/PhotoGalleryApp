namespace PhotoGalleryApp.Models
{
    public class Photo
    {
        public int Id { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string OriginalFileName { get; set; } = string.Empty;

        public string StoragePath { get; set; } = string.Empty;

        public string ThumbnailPath { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public long SizeBytes { get; set; }

        public int Width { get; set; }

        public int Height { get; set; }

        public string Description { get; set; } = string.Empty;

        public DateTime UploadedAt { get; set; }

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;

        public ICollection<PhotoHashtag> PhotoHashtags { get; set; } = new List<PhotoHashtag>();
    }
}