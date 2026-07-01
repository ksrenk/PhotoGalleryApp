namespace PhotoGalleryApp.Models
{
    public class ActionLog
    {
        public int Id { get; set; }

        public string? UserId { get; set; }

        public string UserName { get; set; } = "Anonymous";

        public string Operation { get; set; } = string.Empty;

        public string EntityName { get; set; } = string.Empty;

        public string? EntityId { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? IpAddress { get; set; }
    }
}