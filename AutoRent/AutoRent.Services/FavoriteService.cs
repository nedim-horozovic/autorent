using AutoRent.Model.Exceptions;
using AutoRent.Model.Responses;
using AutoRent.Services.Database;
using Microsoft.EntityFrameworkCore;

namespace AutoRent.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly AutoRentDbContext _dbContext;
        private readonly IAuthenticatedUserAccessor _userAccessor;
        private readonly IVehicleService _vehicleService;

        public FavoriteService(
            AutoRentDbContext dbContext,
            IAuthenticatedUserAccessor userAccessor,
            IVehicleService vehicleService)
        {
            _dbContext = dbContext;
            _userAccessor = userAccessor;
            _vehicleService = vehicleService;
        }

        public async Task<List<VehicleResponse>> GetMineAsync()
        {
            var userId = RequireUserId();
            var vehicleIds = await _dbContext.Favorites
                .AsNoTracking()
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => f.VehicleId)
                .ToListAsync();

            var vehicles = new List<VehicleResponse>();
            foreach (var vehicleId in vehicleIds)
            {
                vehicles.Add(await _vehicleService.GetByIdAsync(vehicleId));
            }

            return vehicles;
        }

        public async Task<FavoriteStatusResponse> GetStatusAsync(int vehicleId)
        {
            var userId = RequireUserId();
            await EnsureVehicleExistsAsync(vehicleId);

            var isFavorite = await _dbContext.Favorites
                .AnyAsync(f => f.UserId == userId && f.VehicleId == vehicleId);

            return new FavoriteStatusResponse
            {
                VehicleId = vehicleId,
                IsFavorite = isFavorite
            };
        }

        public async Task<FavoriteStatusResponse> AddAsync(int vehicleId)
        {
            var userId = RequireUserId();
            await EnsureVehicleExistsAsync(vehicleId);

            var exists = await _dbContext.Favorites
                .AnyAsync(f => f.UserId == userId && f.VehicleId == vehicleId);

            if (exists)
            {
                throw new ClinetException("Vehicle is already in favorites.");
            }

            _dbContext.Favorites.Add(new Favorite
            {
                UserId = userId,
                VehicleId = vehicleId,
                CreatedAt = DateTime.UtcNow
            });
            await _dbContext.SaveChangesAsync();

            return new FavoriteStatusResponse
            {
                VehicleId = vehicleId,
                IsFavorite = true
            };
        }

        public async Task RemoveAsync(int vehicleId)
        {
            var userId = RequireUserId();
            var favorite = await _dbContext.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.VehicleId == vehicleId);

            if (favorite == null)
            {
                throw new KeyNotFoundException($"Favorite for vehicle {vehicleId} was not found.");
            }

            _dbContext.Favorites.Remove(favorite);
            await _dbContext.SaveChangesAsync();
        }

        private int RequireUserId()
        {
            var userId = _userAccessor.GetUserId();
            if (!userId.HasValue)
            {
                throw new ClinetException("User is not authenticated.");
            }

            return userId.Value;
        }

        private async Task EnsureVehicleExistsAsync(int vehicleId)
        {
            var exists = await _dbContext.Vehicles.AnyAsync(v => v.Id == vehicleId);
            if (!exists)
            {
                throw new KeyNotFoundException($"Vehicle with id {vehicleId} not found.");
            }
        }
    }
}
