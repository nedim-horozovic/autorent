using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;

namespace AutoRent.Services
{
    public interface IServiceRecordService
    {
        Task<PageResult<ServiceRecordResponse>> GetAllAsync(ServiceRecordSearch? search);
        Task<ServiceRecordResponse> GetByIdAsync(int id);
        Task<ServiceRecordResponse> CreateAsync(ServiceRecordInsertRequest request);
        Task<ServiceRecordResponse> CompleteAsync(int id);
    }
}
