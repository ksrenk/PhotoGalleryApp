namespace PhotoGalleryApp.Services.Packages
{
    public static class PackageUsageCalculator
    {
        public static double CalculateStoragePercentage(long usedBytes, long maxBytes)
        {
            if (maxBytes <= 0)
            {
                return 0;
            }

            var percentage = (double)usedBytes / maxBytes * 100;

            return Math.Min(percentage, 100);
        }

        public static long CalculateRemainingStorage(long usedBytes, long maxBytes)
        {
            if (maxBytes <= 0)
            {
                return 0;
            }

            var remaining = maxBytes - usedBytes;

            return remaining < 0 ? 0 : remaining;
        }

        public static bool HasEnoughStorage(long usedBytes, long maxBytes, long newFileSize)
        {
            if (maxBytes <= 0 || newFileSize < 0)
            {
                return false;
            }

            return usedBytes + newFileSize <= maxBytes;
        }
    }
}