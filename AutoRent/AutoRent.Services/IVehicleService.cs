using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;

namespace AutoRent.Services
{
    public interface IVehicleService : IBaseCRUDService<VehicleResponse, VehicleSearch, VehicleInsertRequest, VehicleUpdateRequest>
    {
        Task<List<VehicleImageResponse>> GetImagesAsync(int vehicleId);
        Task<VehicleImageContentResponse> GetImageContentAsync(int vehicleId, int imageId);
        Task<VehicleImageResponse> UploadImageAsync(int vehicleId, string fileName, string? contentType, byte[] content, bool isPrimary);
        Task SetPrimaryImageAsync(int vehicleId, int imageId);
        Task DeleteImageAsync(int vehicleId, int imageId);
    }
}
