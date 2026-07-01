namespace PhotoGalleryApp.Services.Metrics
{
    public class AppMetrics : IAppMetrics
    {
        private long _photoUploadsTotal;
        private long _photoDownloadsTotal;
        private long _photoSearchesTotal;
        private long _failedLoginAttemptsTotal;
        private long _imageProcessingCount;
        private long _imageProcessingTotalMilliseconds;

        public void IncrementPhotoUploads()
        {
            Interlocked.Increment(ref _photoUploadsTotal);
        }

        public void IncrementPhotoDownloads()
        {
            Interlocked.Increment(ref _photoDownloadsTotal);
        }

        public void IncrementPhotoSearches()
        {
            Interlocked.Increment(ref _photoSearchesTotal);
        }

        public void IncrementFailedLoginAttempts()
        {
            Interlocked.Increment(ref _failedLoginAttemptsTotal);
        }

        public void RecordImageProcessing(long elapsedMilliseconds)
        {
            Interlocked.Increment(ref _imageProcessingCount);
            Interlocked.Add(ref _imageProcessingTotalMilliseconds, elapsedMilliseconds);
        }

        public MetricsSnapshot GetSnapshot()
        {
            var imageProcessingCount = Interlocked.Read(ref _imageProcessingCount);
            var imageProcessingTotalMilliseconds = Interlocked.Read(ref _imageProcessingTotalMilliseconds);

            return new MetricsSnapshot
            {
                PhotoUploadsTotal = Interlocked.Read(ref _photoUploadsTotal),
                PhotoDownloadsTotal = Interlocked.Read(ref _photoDownloadsTotal),
                PhotoSearchesTotal = Interlocked.Read(ref _photoSearchesTotal),
                FailedLoginAttemptsTotal = Interlocked.Read(ref _failedLoginAttemptsTotal),
                ImageProcessingCount = imageProcessingCount,
                ImageProcessingTotalMilliseconds = imageProcessingTotalMilliseconds,
                AverageImageProcessingMilliseconds = imageProcessingCount == 0
                    ? 0
                    : (double)imageProcessingTotalMilliseconds / imageProcessingCount
            };
        }
    }
}