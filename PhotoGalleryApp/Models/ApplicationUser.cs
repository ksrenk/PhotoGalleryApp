using Microsoft.AspNetCore.Identity;

namespace PhotoGalleryApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string DisplayName { get; set; } = string.Empty;

        public int CurrentPackageId { get; set; }
        public Package CurrentPackage { get; set; } = null!;

        public int? PendingPackageId { get; set; }
        public Package? PendingPackage { get; set; }

        public DateOnly? PackageChangeEffectiveDate { get; set; }
        public DateOnly? LastPackageChangeRequestDate { get; set; }

        public long UsedStorageBytes { get; set; }

        public ICollection<Photo> Photos { get; set; } = new List<Photo>();
    }
}