using AutoRent.Model;
using AutoRent.Model.Exceptions;
using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Services.Database;
using Microsoft.EntityFrameworkCore;

namespace AutoRent.Services
{
    public class RecommendationSignalService : IRecommendationSignalService
    {
        private readonly AutoRentDbContext _dbContext;
        private readonly IAuthenticatedUserAccessor _userAccessor;

        public RecommendationSignalService(
            AutoRentDbContext dbContext,
            IAuthenticatedUserAccessor userAccessor)
        {
            _dbContext = dbContext;
            _userAccessor = userAccessor;
        }

        public async Task<List<RecommendationSignalResponse>> GetMineAsync()
        {
            var userId = RequireUserId();
            var signals = await _dbContext.RecommendationSignals
                .AsNoTracking()
                .Include(s => s.Category)
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();

            return signals.Select(Map).ToList();
        }

        public async Task<RecommendationSignalResponse> AddAsync(RecommendationSignalInsertRequest request)
        {
            var userId = RequireUserId();

            if (!Enum.TryParse<RecommendationSignalType>(request.SignalType, true, out var signalType)
                || !Enum.IsDefined(signalType))
            {
                throw new ClinetException("Signal type must be Search or CategoryView.");
            }

            var signal = new RecommendationSignal
            {
                UserId = userId,
                SignalType = signalType,
                CreatedAt = DateTime.UtcNow
            };

            if (signalType == RecommendationSignalType.Search)
            {
                var searchText = request.SearchText?.Trim();
                if (string.IsNullOrWhiteSpace(searchText))
                {
                    throw new ClinetException("Search text is required.");
                }

                if (searchText.Length > 100)
                {
                    throw new ClinetException("Search text cannot be longer than 100 characters.");
                }

                signal.SearchText = searchText;
            }
            else
            {
                if (!request.CategoryId.HasValue)
                {
                    throw new ClinetException("Category is required.");
                }

                var categoryExists = await _dbContext.VehicleCategories
                    .AnyAsync(c => c.Id == request.CategoryId.Value);
                if (!categoryExists)
                {
                    throw new KeyNotFoundException($"Vehicle category with id {request.CategoryId.Value} not found.");
                }

                signal.CategoryId = request.CategoryId.Value;
            }

            _dbContext.RecommendationSignals.Add(signal);
            await _dbContext.SaveChangesAsync();

            if (signal.CategoryId.HasValue)
            {
                signal.Category = await _dbContext.VehicleCategories
                    .AsNoTracking()
                    .FirstAsync(c => c.Id == signal.CategoryId.Value);
            }

            return Map(signal);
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

        private static RecommendationSignalResponse Map(RecommendationSignal signal)
        {
            return new RecommendationSignalResponse
            {
                Id = signal.Id,
                SignalType = signal.SignalType.ToString(),
                SearchText = signal.SearchText,
                CategoryId = signal.CategoryId,
                CategoryName = signal.Category?.Name,
                CreatedAt = signal.CreatedAt
            };
        }
    }
}
