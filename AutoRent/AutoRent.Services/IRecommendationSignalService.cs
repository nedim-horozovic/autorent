using AutoRent.Model.Requests;
using AutoRent.Model.Responses;

namespace AutoRent.Services
{
    public interface IRecommendationSignalService
    {
        Task<List<RecommendationSignalResponse>> GetMineAsync();
        Task<RecommendationSignalResponse> AddAsync(RecommendationSignalInsertRequest request);
    }
}
