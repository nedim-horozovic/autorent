using AutoRent.Model.Responses;

namespace AutoRent.Services
{
    public interface IFavoriteService
    {
        Task<List<VehicleResponse>> GetMineAsync();
        Task<FavoriteStatusResponse> GetStatusAsync(int vehicleId);
        Task<FavoriteStatusResponse> AddAsync(int vehicleId);
        Task RemoveAsync(int vehicleId);
    }
}
