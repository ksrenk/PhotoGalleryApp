namespace PhotoGalleryApp.Services.Metrics
{
    public interface IAppMetrics
    {
        void IncrementPhotoUploads();
        void IncrementPhotoDownloads();
        void IncrementPhotoSearches();
        void IncrementFailedLoginAttempts();
        void RecordImageProcessing(long elapsedMilliseconds);
        MetricsSnapshot GetSnapshot();
    }
}