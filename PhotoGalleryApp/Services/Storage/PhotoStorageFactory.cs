namespace PhotoGalleryApp.Services.Storage
{
    public class PhotoStorageFactory
    {
        private readonly IConfiguration _configuration;
        private readonly LocalPhotoStorageService _localStorageService;
        private readonly CloudPhotoStorageService _cloudStorageService;

        public PhotoStorageFactory(
            IConfiguration configuration,
            LocalPhotoStorageService localStorageService,
            CloudPhotoStorageService cloudStorageService)
        {
            _configuration = configuration;
            _localStorageService = localStorageService;
            _cloudStorageService = cloudStorageService;
        }

        public IPhotoStorageService Create()
        {
            var provider = _configuration["Storage:Provider"] ?? "Local";

            return provider.Equals("Cloud", StringComparison.OrdinalIgnoreCase)
                ? _cloudStorageService
                : _localStorageService;
        }
    }
}