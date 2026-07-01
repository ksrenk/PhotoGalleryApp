using System.Net;
using Xunit;

namespace PhotoGalleryApp.Tests.Integration
{
    public class PhotoPagesIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public PhotoPagesIntegrationTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Index_ReturnsSuccessStatusCode()
        {
            var response = await _client.GetAsync("/Photo");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Search_WithoutFilters_ReturnsSeededPhotos()
        {
            var response = await _client.GetAsync("/Photo/Search");

            response.EnsureSuccessStatusCode();

            var html = await response.Content.ReadAsStringAsync();

            Assert.Contains("Beautiful nature photo", html);
            Assert.Contains("City skyline photo", html);
        }

        [Fact]
        public async Task Search_ByHashtag_ReturnsMatchingPhoto()
        {
            var response = await _client.GetAsync("/Photo/Search?hashtag=nature");

            response.EnsureSuccessStatusCode();

            var html = await response.Content.ReadAsStringAsync();

            Assert.Contains("Beautiful nature photo", html);
        }

        [Fact]
        public async Task Search_ByAuthor_ReturnsUserPhotos()
        {
            var response = await _client.GetAsync("/Photo/Search?author=test@example.com");

            response.EnsureSuccessStatusCode();

            var html = await response.Content.ReadAsStringAsync();

            Assert.Contains("Beautiful nature photo", html);
            Assert.Contains("City skyline photo", html);
        }

        [Fact]
        public async Task Details_ForExistingPhoto_ReturnsPhotoDetails()
        {
            var response = await _client.GetAsync("/Photo/Details/1");

            response.EnsureSuccessStatusCode();

            var html = await response.Content.ReadAsStringAsync();

            Assert.Contains("Beautiful nature photo", html);
        }
    }
}