using AutoRent.Model.Responses;

namespace AutoRent.Services
{
    public interface IDashboardService
    {
        Task<DashboardResponse> GetAsync();
    }
}
