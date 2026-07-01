using PhotoGalleryApp.Models;

namespace PhotoGalleryApp.Services.Photos
{
    public class PhotoAuthorizationService : IPhotoAuthorizationService
    {
        public bool CanEditOrDelete(Photo photo, string? userId, bool isAdmin)
        {
            if (photo == null)
                return false;

            if (isAdmin)
                return true;

            if (string.IsNullOrWhiteSpace(userId))
                return false;

            return photo.UserId == userId;
        }
    }
}