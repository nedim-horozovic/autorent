using AutoRent.Model.Responses;

namespace AutoRent.Services
{
    public interface IRecommendationService
    {
        Task<List<RecommendationResponse>> GetMineAsync();
    }
}
