using Microsoft.EntityFrameworkCore;

namespace AutoRent.Services.Database
{
    public partial class AutoRentDbContext : DbContext
    {

        private void CreateConfiguration(ModelBuilder modelBuilder)
        {
            // Configure UserRole relationships
            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(ur => ur.UserRoles)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(ur => ur.UserRoles)
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Country>()
                .HasIndex(c => c.Name)
                .IsUnique();

            modelBuilder.Entity<Country>()
                .HasIndex(c => c.Code)
                .IsUnique();

            modelBuilder.Entity<City>()
                .HasOne(c => c.Country)
                .WithMany(c => c.Cities)
                .HasForeignKey(c => c.CountryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<City>()
                .HasIndex(c => new { c.CountryId, c.Name })
                .IsUnique();

            modelBuilder.Entity<VehicleCategory>()
                .HasIndex(c => c.Name)
                .IsUnique();

            modelBuilder.Entity<FuelType>()
                .HasIndex(f => f.Name)
                .IsUnique();

            modelBuilder.Entity<TransmissionType>()
                .HasIndex(t => t.Name)
                .IsUnique();

            modelBuilder.Entity<PickupLocation>()
                .HasOne(p => p.City)
                .WithMany(c => c.PickupLocations)
                .HasForeignKey(p => p.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PickupLocation>()
                .HasIndex(p => p.Name)
                .IsUnique();
        }
    }
}
