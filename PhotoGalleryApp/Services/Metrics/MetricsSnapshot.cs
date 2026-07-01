namespace PhotoGalleryApp.Services.Metrics
{
    public class MetricsSnapshot
    {
        public long PhotoUploadsTotal { get; set; }
        public long PhotoDownloadsTotal { get; set; }
        public long PhotoSearchesTotal { get; set; }
        public long FailedLoginAttemptsTotal { get; set; }
        public long ImageProcessingCount { get; set; }
        public long ImageProcessingTotalMilliseconds { get; set; }
        public double AverageImageProcessingMilliseconds { get; set; }
    }
}