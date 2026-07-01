using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PhotoGalleryApp.Models;

namespace PhotoGalleryApp.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Package> Packages { get; set; }
        public DbSet<Photo> Photos { get; set; }
        public DbSet<Hashtag> Hashtags { get; set; }
        public DbSet<PhotoHashtag> PhotoHashtags { get; set; }
        public DbSet<ActionLog> ActionLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<PhotoHashtag>()
                .HasKey(ph => new { ph.PhotoId, ph.HashtagId });

            builder.Entity<ApplicationUser>()
                .HasOne(u => u.CurrentPackage)
                .WithMany()
                .HasForeignKey(u => u.CurrentPackageId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ApplicationUser>()
                .HasOne(u => u.PendingPackage)
                .WithMany()
                .HasForeignKey(u => u.PendingPackageId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}