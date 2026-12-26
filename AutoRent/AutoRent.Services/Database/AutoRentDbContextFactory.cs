using AutoRent.Services.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AutoRent.Services.Database
{
    public class AutoRentDbContextFactory : IDesignTimeDbContextFactory<AutoRentDbContext>
    {
        public AutoRentDbContext CreateDbContext(string[] args)
        {
            EnvLoader.Load();

            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                ?? Environment.GetEnvironmentVariable("CONNECTION_STRING");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("Connection string is missing. Copy .env.example to .env and set CONNECTION_STRING.");
            }

            var optionsBuilder = new DbContextOptionsBuilder<AutoRentDbContext>();
            optionsBuilder.UseSqlServer(connectionString);
            return new AutoRentDbContext(optionsBuilder.Options);
        }
    }
}
