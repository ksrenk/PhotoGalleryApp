using PhotoGalleryApp.Models;

namespace PhotoGalleryApp.Services.Photos
{
    public interface IPhotoAuthorizationService
    {
        bool CanEditOrDelete(Photo photo, string? userId, bool isAdmin);
    }
}