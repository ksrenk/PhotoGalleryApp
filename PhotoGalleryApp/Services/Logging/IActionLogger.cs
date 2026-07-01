namespace PhotoGalleryApp.Services.Logging
{
    public interface IActionLogger
    {
        Task LogAsync(
            string operation,
            string entityName,
            string? entityId = null);
    }
}