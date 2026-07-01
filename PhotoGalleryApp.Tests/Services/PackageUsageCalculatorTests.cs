using PhotoGalleryApp.Services.Packages;

namespace PhotoGalleryApp.Tests.Services
{
    public class PackageUsageCalculatorTests
    {
        [Fact]
        public void CalculateStoragePercentage_ReturnsZero_WhenMaxBytesIsZero()
        {
            var result = PackageUsageCalculator.CalculateStoragePercentage(500, 0);

            Assert.Equal(0, result);
        }

        [Fact]
        public void CalculateStoragePercentage_ReturnsCorrectPercentage()
        {
            var result = PackageUsageCalculator.CalculateStoragePercentage(50, 100);

            Assert.Equal(50, result);
        }

        [Fact]
        public void CalculateStoragePercentage_DoesNotGoAboveOneHundred()
        {
            var result = PackageUsageCalculator.CalculateStoragePercentage(150, 100);

            Assert.Equal(100, result);
        }

        [Fact]
        public void CalculateRemainingStorage_ReturnsCorrectRemainingBytes()
        {
            var result = PackageUsageCalculator.CalculateRemainingStorage(40, 100);

            Assert.Equal(60, result);
        }

        [Fact]
        public void HasEnoughStorage_ReturnsTrue_WhenFileFits()
        {
            var result = PackageUsageCalculator.HasEnoughStorage(40, 100, 50);

            Assert.True(result);
        }

        [Fact]
        public void HasEnoughStorage_ReturnsFalse_WhenFileDoesNotFit()
        {
            var result = PackageUsageCalculator.HasEnoughStorage(80, 100, 30);

            Assert.False(result);
        }
    }
}