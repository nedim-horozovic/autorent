using Microsoft.EntityFrameworkCore;

namespace AutoRent.Services.Database
{
    public partial class AutoRentDbContext : DbContext
    {
        private void CreateSeed(ModelBuilder modelBuilder)
        {
            SeedRoles(modelBuilder);
            SeedUsers(modelBuilder);
            SeedUserRoles(modelBuilder);
            SeedCodebooks(modelBuilder);
        }

        private void SeedCodebooks(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Country>().HasData(
                new Country { Id = 1, Name = "Bosnia and Herzegovina", Code = "BA", IsActive = true },
                new Country { Id = 2, Name = "Croatia", Code = "HR", IsActive = true },
                new Country { Id = 3, Name = "Serbia", Code = "RS", IsActive = true }
            );

            modelBuilder.Entity<City>().HasData(
                new City { Id = 1, Name = "Sarajevo", CountryId = 1, IsActive = true },
                new City { Id = 2, Name = "Mostar", CountryId = 1, IsActive = true },
                new City { Id = 3, Name = "Banja Luka", CountryId = 1, IsActive = true },
                new City { Id = 4, Name = "Tuzla", CountryId = 1, IsActive = true },
                new City { Id = 5, Name = "Zenica", CountryId = 1, IsActive = true },
                new City { Id = 6, Name = "Zagreb", CountryId = 2, IsActive = true },
                new City { Id = 7, Name = "Split", CountryId = 2, IsActive = true },
                new City { Id = 8, Name = "Belgrade", CountryId = 3, IsActive = true }
            );

            modelBuilder.Entity<VehicleCategory>().HasData(
                new VehicleCategory { Id = 1, Name = "Economy", Description = "Small cars for city driving", IsActive = true },
                new VehicleCategory { Id = 2, Name = "Compact", Description = "Compact cars for daily rental", IsActive = true },
                new VehicleCategory { Id = 3, Name = "SUV", Description = "Sport utility vehicles", IsActive = true },
                new VehicleCategory { Id = 4, Name = "Van", Description = "Vans for passengers or cargo", IsActive = true },
                new VehicleCategory { Id = 5, Name = "Forklift", Description = "Warehouse forklifts", IsActive = true },
                new VehicleCategory { Id = 6, Name = "Excavator", Description = "Light excavators", IsActive = true }
            );

            modelBuilder.Entity<FuelType>().HasData(
                new FuelType { Id = 1, Name = "Petrol", IsActive = true },
                new FuelType { Id = 2, Name = "Diesel", IsActive = true },
                new FuelType { Id = 3, Name = "Hybrid", IsActive = true },
                new FuelType { Id = 4, Name = "Electric", IsActive = true }
            );

            modelBuilder.Entity<TransmissionType>().HasData(
                new TransmissionType { Id = 1, Name = "Manual", IsActive = true },
                new TransmissionType { Id = 2, Name = "Automatic", IsActive = true }
            );

            modelBuilder.Entity<PickupLocation>().HasData(
                new PickupLocation { Id = 1, Name = "Sarajevo Airport", Address = "Butmirska cesta bb", CityId = 1, IsActive = true },
                new PickupLocation { Id = 2, Name = "Sarajevo Center", Address = "Ferhadija 12", CityId = 1, IsActive = true },
                new PickupLocation { Id = 3, Name = "Mostar Center", Address = "Brace Fejica 8", CityId = 2, IsActive = true },
                new PickupLocation { Id = 4, Name = "Banja Luka Center", Address = "Kralja Petra I 15", CityId = 3, IsActive = true },
                new PickupLocation { Id = 5, Name = "Zagreb Airport", Address = "Rudolfa Fizira 21", CityId = 6, IsActive = true },
                new PickupLocation { Id = 6, Name = "Split Center", Address = "Obala kneza Domagoja 4", CityId = 7, IsActive = true }
            );
        }

        private void SeedRoles(ModelBuilder modelBuilder)
        {
            // Seed Roles - deterministic Ids: 1 = Admin, 2 = Customer
            modelBuilder.Entity<Role>().HasData(
                new
                {
                    Id = 1,
                    Name = "Admin",
                    Description = "Administrator role with full permissions",
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 3, 9, 0, 0, 0, DateTimeKind.Utc)
                },
                new
                {
                    Id = 2,
                    Name = "Customer",
                    Description = "Default customer role",
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 3, 9, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        }

        private void SeedUsers(ModelBuilder modelBuilder)
        {
            // Seed Users - template admins and customers, plus desktop/test and mobile/test
            modelBuilder.Entity<User>().HasData(
                new
                {
                    Id = 1,
                    FirstName = "Alice",
                    LastName = "Admin",
                    Email = "admin1@gmail.com",
                    Username = "admin1",
                    PasswordHash = "5kRBQg4Ufcx4hAknG7P9zhfLPvY=", // Test123
                    PasswordSalt = "FmvmUwPsJyRRffhNRQvbrA==",
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 3, 9, 0, 0, 0, DateTimeKind.Utc),
                    LastLoginAt = (DateTime?)null,
                    PhoneNumber = (string?)null
                },
                new
                {
                    Id = 2,
                    FirstName = "Bob",
                    LastName = "Admin",
                    Email = "admin2@gmail.com",
                    Username = "admin2",
                    PasswordHash = "GBoyh1WP+OMgGjqRj6vK6L1+oGc=", // Test123
                    PasswordSalt = "0AXpKx6xRp9xM42jCf/PiA==",
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 3, 9, 0, 0, 0, DateTimeKind.Utc),
                    LastLoginAt = (DateTime?)null,
                    PhoneNumber = (string?)null
                },
                new
                {
                    Id = 3,
                    FirstName = "Carol",
                    LastName = "Admin",
                    Email = "admin3@gmail.com",
                    Username = "admin3",
                    PasswordHash = "x6JHKCTQywdAzTcZxGWFvrKPORM=", // Test123
                    PasswordSalt = "IwhTfKQNgyqWfOlTqCDXrg==",
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 3, 9, 0, 0, 0, DateTimeKind.Utc),
                    LastLoginAt = (DateTime?)null,
                    PhoneNumber = (string?)null
                },
                new
                {
                    Id = 4,
                    FirstName = "Dave",
                    LastName = "Customer",
                    Email = "customer1@gmail.com",
                    Username = "customer1",
                    PasswordHash = "E0fA2/f9GZvIRRt/cgqQemG/Cog=", // Test123
                    PasswordSalt = "TiJxWTJcd7sBSiWNbhK9Vw==",
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 3, 9, 0, 0, 0, DateTimeKind.Utc),
                    LastLoginAt = (DateTime?)null,
                    PhoneNumber = (string?)null
                },
                new
                {
                    Id = 5,
                    FirstName = "Eve",
                    LastName = "Customer",
                    Email = "customer2@gmail.com",
                    Username = "customer2",
                    PasswordHash = "Ov4LxpWKXXV9dwMYvBgqODdzIt0=", // Test123
                    PasswordSalt = "KtWF6g7SemBqs4nVWV4Ziw==",
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 3, 9, 0, 0, 0, DateTimeKind.Utc),
                    LastLoginAt = (DateTime?)null,
                    PhoneNumber = (string?)null
                },
                new
                {
                    Id = 6,
                    FirstName = "Desktop",
                    LastName = "Admin",
                    Email = "desktop@autorent.local",
                    Username = "desktop",
                    PasswordHash = "rG+G1psOmhdBesuOJGAOAgCnYAg=", // test
                    PasswordSalt = "/n+z6xjB7oH+N0XJ7W2pAA==",
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 3, 9, 0, 0, 0, DateTimeKind.Utc),
                    LastLoginAt = (DateTime?)null,
                    PhoneNumber = (string?)null
                },
                new
                {
                    Id = 7,
                    FirstName = "Mobile",
                    LastName = "Customer",
                    Email = "mobile@autorent.local",
                    Username = "mobile",
                    PasswordHash = "R4f33y8HYQcRB6at4I7SthtYtL8=", // test
                    PasswordSalt = "gjW189uMvHPJanbNRf2tkA==",
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 3, 9, 0, 0, 0, DateTimeKind.Utc),
                    LastLoginAt = (DateTime?)null,
                    PhoneNumber = (string?)null
                }
            );
        }

        private void SeedUserRoles(ModelBuilder modelBuilder)
        {
            // Map users to roles (UserRole has its own Id PK)
            // Admin role = RoleId 1, Customer role = RoleId 2
            modelBuilder.Entity<UserRole>().HasData(
                new
                {
                    Id = 1,
                    UserId = 1,
                    RoleId = 1,
                    DateAssigned = new DateTime(2026, 3, 9, 0, 0, 0, DateTimeKind.Utc)
                },
                new
                {
                    Id = 2,
                    UserId = 2,
                    RoleId = 1,
                    DateAssigned = new DateTime(2026, 3, 9, 0, 0, 0, DateTimeKind.Utc)
                },
                new
                {
                    Id = 3,
                    UserId = 3,
                    RoleId = 1,
                    DateAssigned = new DateTime(2026, 3, 9, 0, 0, 0, DateTimeKind.Utc)
                },
                new
                {
                    Id = 4,
                    UserId = 4,
                    RoleId = 2,
                    DateAssigned = new DateTime(2026, 3, 9, 0, 0, 0, DateTimeKind.Utc)
                },
                new
                {
                    Id = 5,
                    UserId = 5,
                    RoleId = 2,
                    DateAssigned = new DateTime(2026, 3, 9, 0, 0, 0, DateTimeKind.Utc)
                },
                new
                {
                    Id = 6,
                    UserId = 6,
                    RoleId = 1,
                    DateAssigned = new DateTime(2026, 3, 9, 0, 0, 0, DateTimeKind.Utc)
                },
                new
                {
                    Id = 7,
                    UserId = 7,
                    RoleId = 2,
                    DateAssigned = new DateTime(2026, 3, 9, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}
