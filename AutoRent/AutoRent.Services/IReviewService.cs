using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;

namespace AutoRent.Services
{
    public interface IReviewService
    {
        Task<PageResult<ReviewResponse>> GetAllAsync(ReviewSearch? search);
        Task<List<ReviewResponse>> GetMineAsync();
        Task<List<ReviewEligibleResponse>> GetEligibleAsync();
        Task<ReviewResponse> CreateAsync(ReviewInsertRequest request);
    }
}
