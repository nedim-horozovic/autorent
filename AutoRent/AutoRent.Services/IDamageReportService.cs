using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;

namespace AutoRent.Services
{
    public interface IDamageReportService
    {
        Task<PageResult<DamageReportResponse>> GetAllAsync(DamageReportSearch? search);
        Task<List<DamageReportResponse>> GetMineAsync();
        Task<DamageReportResponse> GetByIdAsync(int id);
        Task<DamageReportResponse> CreateAsync(DamageReportInsertRequest request);
        Task<List<DamageReportPhotoResponse>> GetPhotosAsync(int id);
        Task<DamageReportPhotoContentResponse> GetPhotoContentAsync(int id, int photoId);
        Task<DamageReportPhotoResponse> UploadPhotoAsync(int id, string fileName, string? contentType, byte[] content);
        Task<DamageReportResponse> StartAsync(int id);
        Task<DamageReportResponse> ResolveAsync(int id);
        Task<DamageReportResponse> AssignAsync(int id, DamageReportAssignRequest request);
    }
}
