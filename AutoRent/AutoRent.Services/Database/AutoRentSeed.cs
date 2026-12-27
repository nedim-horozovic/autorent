using AutoRent.Model;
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
            SeedVehicles(modelBuilder);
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

        private void SeedVehicles(ModelBuilder modelBuilder)
        {
            var seededAt = new DateTime(2026, 3, 9, 0, 0, 0, DateTimeKind.Utc);

            modelBuilder.Entity<Vehicle>().HasData(
                new Vehicle { Id = 1, Name = "Volkswagen Golf", Description = "Compact hatchback for city and highway trips.", CategoryId = 1, DailyPrice = 45m, RegistrationNumber = "A12-J-123", FuelTypeId = 1, TransmissionTypeId = 1, Seats = 5, Status = VehicleStatus.Available, PickupLocationId = 1, CreatedAt = seededAt },
                new Vehicle { Id = 2, Name = "Toyota Corolla", Description = "Reliable compact sedan with hybrid drive.", CategoryId = 2, DailyPrice = 55m, RegistrationNumber = "A23-E-456", FuelTypeId = 3, TransmissionTypeId = 2, Seats = 5, Status = VehicleStatus.Available, PickupLocationId = 2, CreatedAt = seededAt },
                new Vehicle { Id = 3, Name = "Skoda Octavia", Description = "Spacious compact car for longer rentals.", CategoryId = 2, DailyPrice = 60m, RegistrationNumber = "E45-M-789", FuelTypeId = 2, TransmissionTypeId = 1, Seats = 5, Status = VehicleStatus.Available, PickupLocationId = 3, CreatedAt = seededAt },
                new Vehicle { Id = 4, Name = "Hyundai Tucson", Description = "SUV with extra luggage space.", CategoryId = 3, DailyPrice = 85m, RegistrationNumber = "A67-K-321", FuelTypeId = 2, TransmissionTypeId = 2, Seats = 5, Status = VehicleStatus.Available, PickupLocationId = 4, CreatedAt = seededAt },
                new Vehicle { Id = 5, Name = "Mercedes Vito", Description = "Passenger van for groups and airport transfers.", CategoryId = 4, DailyPrice = 95m, RegistrationNumber = "J12-A-654", FuelTypeId = 2, TransmissionTypeId = 1, Seats = 8, Status = VehicleStatus.Available, PickupLocationId = 1, CreatedAt = seededAt },
                new Vehicle { Id = 6, Name = "Toyota 8FG", Description = "Warehouse forklift with 2500 kg capacity.", CategoryId = 5, DailyPrice = 120m, RegistrationNumber = "WH-FL-001", FuelTypeId = 2, TransmissionTypeId = 2, CapacityKg = 2500, Status = VehicleStatus.InService, PickupLocationId = 2, CreatedAt = seededAt },
                new Vehicle { Id = 7, Name = "CAT 301.7", Description = "Light excavator for small construction jobs.", CategoryId = 6, DailyPrice = 180m, RegistrationNumber = "EX-CAT-017", FuelTypeId = 2, TransmissionTypeId = 1, CapacityKg = 1700, Status = VehicleStatus.Available, PickupLocationId = 3, CreatedAt = seededAt },
                new Vehicle { Id = 8, Name = "Renault Clio", Description = "Economy hatchback currently on rent.", CategoryId = 1, DailyPrice = 40m, RegistrationNumber = "A89-T-111", FuelTypeId = 1, TransmissionTypeId = 1, Seats = 5, Status = VehicleStatus.Rented, PickupLocationId = 5, CreatedAt = seededAt },
                new Vehicle { Id = 9, Name = "Volkswagen Passat", Description = "Comfortable compact car for business trips.", CategoryId = 2, DailyPrice = 70m, RegistrationNumber = "A34-B-222", FuelTypeId = 2, TransmissionTypeId = 2, Seats = 5, Status = VehicleStatus.Available, PickupLocationId = 6, CreatedAt = seededAt },
                new Vehicle { Id = 10, Name = "Tesla Model 3", Description = "Electric compact sedan.", CategoryId = 2, DailyPrice = 110m, RegistrationNumber = "A56-C-333", FuelTypeId = 4, TransmissionTypeId = 2, Seats = 5, Status = VehicleStatus.Available, PickupLocationId = 2, CreatedAt = seededAt },
                new Vehicle { Id = 11, Name = "Ford Transit", Description = "Cargo van currently in service.", CategoryId = 4, DailyPrice = 90m, RegistrationNumber = "A78-D-444", FuelTypeId = 2, TransmissionTypeId = 1, Seats = 3, Status = VehicleStatus.InService, PickupLocationId = 4, CreatedAt = seededAt },
                new Vehicle { Id = 12, Name = "Kia Sportage", Description = "Hybrid SUV for mixed city and mountain roads.", CategoryId = 3, DailyPrice = 80m, RegistrationNumber = "A90-E-555", FuelTypeId = 3, TransmissionTypeId = 2, Seats = 5, Status = VehicleStatus.Available, PickupLocationId = 5, CreatedAt = seededAt }
            );

            modelBuilder.Entity<VehicleImage>().HasData(
                new VehicleImage { Id = 1, VehicleId = 1, FileName = "golf.png", ContentType = "image/png", Base64Content = VehicleSeedImages.Golf, IsPrimary = true, CreatedAt = seededAt },
                new VehicleImage { Id = 2, VehicleId = 2, FileName = "corolla.png", ContentType = "image/png", Base64Content = VehicleSeedImages.Corolla, IsPrimary = true, CreatedAt = seededAt },
                new VehicleImage { Id = 3, VehicleId = 3, FileName = "octavia.png", ContentType = "image/png", Base64Content = VehicleSeedImages.Octavia, IsPrimary = true, CreatedAt = seededAt },
                new VehicleImage { Id = 4, VehicleId = 4, FileName = "tucson.png", ContentType = "image/png", Base64Content = VehicleSeedImages.Tucson, IsPrimary = true, CreatedAt = seededAt },
                new VehicleImage { Id = 5, VehicleId = 5, FileName = "vito.png", ContentType = "image/png", Base64Content = VehicleSeedImages.Vito, IsPrimary = true, CreatedAt = seededAt },
                new VehicleImage { Id = 6, VehicleId = 6, FileName = "forklift.png", ContentType = "image/png", Base64Content = VehicleSeedImages.Forklift, IsPrimary = true, CreatedAt = seededAt },
                new VehicleImage { Id = 7, VehicleId = 7, FileName = "excavator.png", ContentType = "image/png", Base64Content = VehicleSeedImages.Excavator, IsPrimary = true, CreatedAt = seededAt },
                new VehicleImage { Id = 8, VehicleId = 8, FileName = "clio.png", ContentType = "image/png", Base64Content = VehicleSeedImages.Clio, IsPrimary = true, CreatedAt = seededAt },
                new VehicleImage { Id = 9, VehicleId = 9, FileName = "passat.png", ContentType = "image/png", Base64Content = VehicleSeedImages.Octavia, IsPrimary = true, CreatedAt = seededAt },
                new VehicleImage { Id = 10, VehicleId = 10, FileName = "tesla.png", ContentType = "image/png", Base64Content = VehicleSeedImages.Corolla, IsPrimary = true, CreatedAt = seededAt },
                new VehicleImage { Id = 11, VehicleId = 11, FileName = "transit.png", ContentType = "image/png", Base64Content = VehicleSeedImages.Vito, IsPrimary = true, CreatedAt = seededAt },
                new VehicleImage { Id = 12, VehicleId = 12, FileName = "sportage.png", ContentType = "image/png", Base64Content = VehicleSeedImages.Tucson, IsPrimary = true, CreatedAt = seededAt }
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
                    PhoneNumber = (string?)null,
                    TokenVersion = 0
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
                    PhoneNumber = (string?)null,
                    TokenVersion = 0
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
                    PhoneNumber = (string?)null,
                    TokenVersion = 0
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
                    PhoneNumber = (string?)null,
                    TokenVersion = 0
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
                    PhoneNumber = (string?)null,
                    TokenVersion = 0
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
                    PhoneNumber = (string?)null,
                    TokenVersion = 0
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
                    PhoneNumber = (string?)null,
                    TokenVersion = 0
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
