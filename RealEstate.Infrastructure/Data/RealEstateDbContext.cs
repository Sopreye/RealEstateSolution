using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RealEatate.Domain.Entities;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Entities.Property;

namespace RealEstate.Infrastructure.Data
{
    public class RealEstateDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
    {
        public RealEstateDbContext(DbContextOptions<RealEstateDbContext> options)
            : base(options) { }

        // Property types
        public DbSet<ResidentialProperty> ResidentialProperties { get; set; }
        public DbSet<CommercialProperty> CommercialProperties { get; set; }
        public DbSet<SpecialUseProperty> LandProperties { get; set; }
        public DbSet<LandIndustrialProperty> LandIndustrialProperties { get; set; }

        // Shared media/docs
        public DbSet<PropertyMedia> PropertyMedias { get; set; }
        public DbSet<PropertyDocument> PropertyDocuments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // One-to-many for BaseProperty → Media
            modelBuilder.Entity<PropertyMedia>()
                .HasOne(pm => pm.Property)
                .WithMany(p => p.Media)
                .HasForeignKey(pm => pm.PropertyId)
                .OnDelete(DeleteBehavior.Cascade);

            // One-to-many for BaseProperty → Document
            modelBuilder.Entity<PropertyDocument>()
                .HasOne(pd => pd.Property)
                .WithMany(p => p.Documents)
                .HasForeignKey(pd => pd.PropertyId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
