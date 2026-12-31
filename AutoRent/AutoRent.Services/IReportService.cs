using AutoRent.Model.Responses;

namespace AutoRent.Services
{
    public interface IReportService
    {
        Task<RevenueReportResponse> GetRevenueAsync(int year, int month);
        Task<TopVehicleReportResponse> GetTopVehiclesAsync(int year, int month);
        Task<byte[]> GetRevenuePdfAsync(int year, int month);
        Task<byte[]> GetTopVehiclesPdfAsync(int year, int month);
    }
}
