using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;

namespace PhotoGalleryApp.Tests.Ui
{
    public class AnonymousUserUiTests : PageTest
    {
        private static string BaseUrl =>
            Environment.GetEnvironmentVariable("APP_BASE_URL")
            ?? "https://localhost:7227";

        public override BrowserNewContextOptions ContextOptions()
        {
            return new BrowserNewContextOptions
            {
                IgnoreHTTPSErrors = true
            };
        }

        [Fact]
        public async Task AnonymousUser_CanOpenHomePage()
        {
            var response = await Page.GotoAsync(BaseUrl);

            Assert.NotNull(response);
            Assert.True(response!.Ok);

            await Expect(Page.Locator("body")).ToBeVisibleAsync();
        }

        [Fact]
        public async Task AnonymousUser_CanOpenSearchPage()
        {
            var response = await Page.GotoAsync($"{BaseUrl}/Photo/Search");

            Assert.NotNull(response);
            Assert.True(response!.Ok);

            await Expect(Page.Locator("body")).ToContainTextAsync("Search");
        }

        [Fact]
        public async Task AnonymousUser_IsRedirectedToLogin_WhenOpeningUploadPage()
        {
            await Page.GotoAsync($"{BaseUrl}/Photo/Upload");

            await Expect(Page).ToHaveURLAsync(new Regex(".*Identity/Account/Login.*"));
            await Expect(Page.Locator("body")).ToContainTextAsync("Log in");
        }

        [Fact]
        public async Task LoginPage_ShowsGoogleAndGitHubButtons()
        {
            var response = await Page.GotoAsync($"{BaseUrl}/Identity/Account/Login");

            Assert.NotNull(response);
            Assert.True(response!.Ok);

            await Expect(Page.Locator("body")).ToContainTextAsync("Google");
            await Expect(Page.Locator("body")).ToContainTextAsync("GitHub");
        }
    }
}