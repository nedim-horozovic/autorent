using AutoRent.Model;
using AutoRent.Model.Exceptions;
using AutoRent.Model.Responses;
using AutoRent.Services.Database;
using Microsoft.EntityFrameworkCore;

namespace AutoRent.Services
{
    public class RecommendationService : IRecommendationService
    {
        private const int RecommendationCount = 5;

        private readonly AutoRentDbContext _dbContext;
        private readonly IAuthenticatedUserAccessor _userAccessor;

        public RecommendationService(
            AutoRentDbContext dbContext,
            IAuthenticatedUserAccessor userAccessor)
        {
            _dbContext = dbContext;
            _userAccessor = userAccessor;
        }

        public async Task<List<RecommendationResponse>> GetMineAsync()
        {
            var userId = RequireUserId();

            var vehicles = await _dbContext.Vehicles
                .AsNoTracking()
                .Include(v => v.Category)
                .Where(v => v.Status != VehicleStatus.InService)
                .ToListAsync();

            var primaryImageIds = (await _dbContext.VehicleImages
                .AsNoTracking()
                .Where(i => i.IsPrimary)
                .Select(i => new { i.VehicleId, i.Id })
                .ToListAsync())
                .GroupBy(i => i.VehicleId)
                .ToDictionary(g => g.Key, g => g.First().Id);

            var signals = await _dbContext.RecommendationSignals
                .AsNoTracking()
                .Where(s => s.UserId == userId)
                .ToListAsync();

            var favorites = await _dbContext.Favorites
                .AsNoTracking()
                .Include(f => f.Vehicle)
                .ThenInclude(v => v.Category)
                .Where(f => f.UserId == userId)
                .ToListAsync();

            var reservations = await _dbContext.Reservations
                .AsNoTracking()
                .Include(r => r.Vehicle)
                .ThenInclude(v => v.Category)
                .Where(r => r.UserId == userId && r.Status != ReservationStatus.Cancelled)
                .ToListAsync();

            var reviews = await _dbContext.Reviews
                .AsNoTracking()
                .Include(r => r.Vehicle)
                .ThenInclude(v => v.Category)
                .Where(r => r.UserId == userId)
                .ToListAsync();

            var popularity = await BuildPopularityAsync();
            var hasHistory = signals.Count > 0
                || favorites.Count > 0
                || reservations.Count > 0
                || reviews.Count > 0;

            if (!hasHistory)
            {
                return RankPopularity(vehicles, primaryImageIds, popularity)
                    .Take(RecommendationCount)
                    .ToList();
            }

            var categoryScores = new Dictionary<int, decimal>();
            var priceValues = new List<decimal>();
            var rentedCategories = reservations
                .Select(r => r.Vehicle.CategoryId)
                .ToHashSet();
            var favoriteCategories = favorites
                .Select(f => f.Vehicle.CategoryId)
                .ToHashSet();
            var viewedCategories = signals
                .Where(s => s.SignalType == RecommendationSignalType.CategoryView && s.CategoryId.HasValue)
                .Select(s => s.CategoryId!.Value)
                .ToHashSet();
            var highlyRatedCategories = reviews
                .Where(r => r.Rating >= 4)
                .Select(r => r.Vehicle.CategoryId)
                .ToHashSet();

            foreach (var signal in signals.Where(s =>
                s.SignalType == RecommendationSignalType.CategoryView && s.CategoryId.HasValue))
            {
                AddScore(categoryScores, signal.CategoryId!.Value, 3);
            }

            foreach (var favorite in favorites)
            {
                AddScore(categoryScores, favorite.Vehicle.CategoryId, 4);
                priceValues.Add(favorite.Vehicle.DailyPrice);
            }

            foreach (var reservation in reservations)
            {
                AddScore(categoryScores, reservation.Vehicle.CategoryId, 5);
                priceValues.Add(reservation.DailyPrice);
            }

            foreach (var review in reviews)
            {
                var weight = review.Rating >= 4 ? 4m : review.Rating <= 2 ? -2m : 1m;
                AddScore(categoryScores, review.Vehicle.CategoryId, weight);
            }

            var searchTexts = signals
                .Where(s => s.SignalType == RecommendationSignalType.Search
                    && !string.IsNullOrWhiteSpace(s.SearchText))
                .Select(s => s.SearchText!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            string? preferredBand = priceValues.Count == 0
                ? null
                : PriceBand(priceValues.Average());

            var excludedVehicleIds = favorites.Select(f => f.VehicleId).ToHashSet();
            foreach (var reservation in reservations.Where(r =>
                r.Status == ReservationStatus.Pending
                || r.Status == ReservationStatus.Confirmed
                || r.Status == ReservationStatus.Active))
            {
                excludedVehicleIds.Add(reservation.VehicleId);
            }

            var scored = new List<RecommendationResponse>();
            foreach (var vehicle in vehicles)
            {
                if (excludedVehicleIds.Contains(vehicle.Id))
                {
                    continue;
                }

                decimal score = 0;
                string? reason = null;

                if (categoryScores.TryGetValue(vehicle.CategoryId, out var categoryScore)
                    && categoryScore > 0)
                {
                    score += categoryScore;
                    reason = CategoryReason(
                        vehicle.Category?.Name ?? "this",
                        vehicle.CategoryId,
                        rentedCategories,
                        favoriteCategories,
                        viewedCategories,
                        highlyRatedCategories);
                }

                if (preferredBand != null && PriceBand(vehicle.DailyPrice) == preferredBand)
                {
                    score += 2;
                    reason ??= "Recommended because it is in your usual price range";
                }

                var matchedSearch = searchTexts.FirstOrDefault(text =>
                    vehicle.Name.Contains(text, StringComparison.OrdinalIgnoreCase)
                    || (vehicle.Category?.Name.Contains(text, StringComparison.OrdinalIgnoreCase) ?? false)
                    || vehicle.Description.Contains(text, StringComparison.OrdinalIgnoreCase));
                if (matchedSearch != null)
                {
                    score += 2;
                    reason ??= $"Recommended because it matches your search for {matchedSearch}";
                }

                if (score <= 0)
                {
                    continue;
                }

                scored.Add(Map(vehicle, primaryImageIds, score, "ContentBased", reason!));
            }

            var recommendations = scored
                .OrderByDescending(r => r.Score)
                .ThenBy(r => r.VehicleName)
                .Take(RecommendationCount)
                .ToList();

            if (recommendations.Count < RecommendationCount)
            {
                var usedIds = recommendations.Select(r => r.VehicleId).ToHashSet();
                recommendations.AddRange(
                    RankPopularity(vehicles, primaryImageIds, popularity)
                        .Where(r => !usedIds.Contains(r.VehicleId)
                            && !excludedVehicleIds.Contains(r.VehicleId))
                        .Take(RecommendationCount - recommendations.Count));
            }

            return recommendations;
        }

        private async Task<Dictionary<int, decimal>> BuildPopularityAsync()
        {
            var reservationCounts = await _dbContext.Reservations
                .AsNoTracking()
                .Where(r => r.Status != ReservationStatus.Cancelled)
                .GroupBy(r => r.VehicleId)
                .Select(g => new { VehicleId = g.Key, Count = g.Count() })
                .ToListAsync();

            var favoriteCounts = await _dbContext.Favorites
                .AsNoTracking()
                .GroupBy(f => f.VehicleId)
                .Select(g => new { VehicleId = g.Key, Count = g.Count() })
                .ToListAsync();

            var ratingAverages = await _dbContext.Reviews
                .AsNoTracking()
                .GroupBy(r => r.VehicleId)
                .Select(g => new { VehicleId = g.Key, Average = g.Average(x => (decimal)x.Rating) })
                .ToListAsync();

            var scores = new Dictionary<int, decimal>();
            foreach (var item in reservationCounts)
            {
                AddScore(scores, item.VehicleId, item.Count * 2);
            }

            foreach (var item in favoriteCounts)
            {
                AddScore(scores, item.VehicleId, item.Count);
            }

            foreach (var item in ratingAverages)
            {
                AddScore(scores, item.VehicleId, item.Average * 3);
            }

            return scores;
        }

        private static List<RecommendationResponse> RankPopularity(
            List<Vehicle> vehicles,
            Dictionary<int, int> primaryImageIds,
            Dictionary<int, decimal> popularity)
        {
            return vehicles
                .Select(vehicle => Map(
                    vehicle,
                    primaryImageIds,
                    popularity.GetValueOrDefault(vehicle.Id),
                    "Popularity",
                    "Popular with other customers"))
                .OrderByDescending(r => r.Score)
                .ThenBy(r => r.VehicleName)
                .ToList();
        }

        private static RecommendationResponse Map(
            Vehicle vehicle,
            Dictionary<int, int> primaryImageIds,
            decimal score,
            string strategy,
            string reason)
        {
            return new RecommendationResponse
            {
                VehicleId = vehicle.Id,
                VehicleName = vehicle.Name,
                CategoryId = vehicle.CategoryId,
                CategoryName = vehicle.Category?.Name ?? string.Empty,
                DailyPrice = vehicle.DailyPrice,
                Currency = Currency.Code,
                Status = vehicle.Status.ToString(),
                PrimaryImageId = primaryImageIds.TryGetValue(vehicle.Id, out var imageId) ? imageId : null,
                Score = score,
                Strategy = strategy,
                Reason = reason
            };
        }

        private static void AddScore(Dictionary<int, decimal> scores, int key, decimal value)
        {
            scores[key] = scores.GetValueOrDefault(key) + value;
        }

        private static string CategoryReason(
            string categoryName,
            int categoryId,
            HashSet<int> rentedCategories,
            HashSet<int> favoriteCategories,
            HashSet<int> viewedCategories,
            HashSet<int> highlyRatedCategories)
        {
            if (rentedCategories.Contains(categoryId))
            {
                return $"Recommended because you often rent {categoryName} vehicles";
            }

            if (favoriteCategories.Contains(categoryId))
            {
                return $"Recommended because you saved {categoryName} vehicles to favorites";
            }

            if (viewedCategories.Contains(categoryId))
            {
                return $"Recommended because you often view {categoryName} vehicles";
            }

            if (highlyRatedCategories.Contains(categoryId))
            {
                return $"Recommended because you rated {categoryName} vehicles highly";
            }

            return $"Recommended because you showed interest in {categoryName} vehicles";
        }

        private static string PriceBand(decimal dailyPrice)
        {
            if (dailyPrice < 60) return "budget";
            if (dailyPrice < 100) return "mid-range";
            return "premium";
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
    }
}
