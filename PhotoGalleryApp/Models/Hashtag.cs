namespace PhotoGalleryApp.Models
{
    public class Hashtag
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public ICollection<PhotoHashtag> PhotoHashtags { get; set; } = new List<PhotoHashtag>();
    }
}