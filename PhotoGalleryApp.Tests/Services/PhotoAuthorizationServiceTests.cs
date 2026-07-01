using PhotoGalleryApp.Models;
using PhotoGalleryApp.Services.Photos;

namespace PhotoGalleryApp.Tests.Services
{
    public class PhotoAuthorizationServiceTests
    {
        private readonly PhotoAuthorizationService _service = new();

        [Fact]
        public void CanEditOrDelete_ReturnsTrue_WhenUserOwnsPhoto()
        {
            var photo = new Photo
            {
                UserId = "user-1"
            };

            var result = _service.CanEditOrDelete(photo, "user-1", false);

            Assert.True(result);
        }

        [Fact]
        public void CanEditOrDelete_ReturnsTrue_WhenUserIsAdmin()
        {
            var photo = new Photo
            {
                UserId = "user-1"
            };

            var result = _service.CanEditOrDelete(photo, "other-user", true);

            Assert.True(result);
        }

        [Fact]
        public void CanEditOrDelete_ReturnsFalse_WhenUserDoesNotOwnPhoto()
        {
            var photo = new Photo
            {
                UserId = "user-1"
            };

            var result = _service.CanEditOrDelete(photo, "user-2", false);

            Assert.False(result);
        }

        [Fact]
        public void CanEditOrDelete_ReturnsFalse_WhenUserIsAnonymous()
        {
            var photo = new Photo
            {
                UserId = "user-1"
            };

            var result = _service.CanEditOrDelete(photo, null, false);

            Assert.False(result);
        }
    }
}