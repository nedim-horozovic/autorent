using AutoRent.Model;
using AutoRent.Model.Exceptions;
using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;
using AutoRent.Services.Database;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace AutoRent.Services
{
    public class ReviewService : IReviewService
    {
        private readonly AutoRentDbContext _dbContext;
        private readonly IAuthenticatedUserAccessor _userAccessor;
        private readonly IValidator<ReviewInsertRequest> _insertValidator;

        public ReviewService(
            AutoRentDbContext dbContext,
            IAuthenticatedUserAccessor userAccessor,
            IValidator<ReviewInsertRequest> insertValidator)
        {
            _dbContext = dbContext;
            _userAccessor = userAccessor;
            _insertValidator = insertValidator;
        }

        public async Task<PageResult<ReviewResponse>> GetAllAsync(ReviewSearch? search)
        {
            RequireAdmin();

            var query = LoadQuery();

            if (search != null)
            {
                if (search.UserId.HasValue)
                {
                    query = query.Where(r => r.UserId == search.UserId.Value);
                }

                if (search.VehicleId.HasValue)
                {
                    query = query.Where(r => r.VehicleId == search.VehicleId.Value);
                }

                if (search.ReservationId.HasValue)
                {
                    query = query.Where(r => r.ReservationId == search.ReservationId.Value);
                }
            }

            query = query.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id);

            var result = new PageResult<ReviewResponse>();
            if (search?.IncludeTotalCount == true)
            {
                result.TotalCount = await query.CountAsync();
            }

            var page = search?.Page ?? 1;
            var pageSize = search?.PageSize ?? 10;
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            result.Items = items.Select(Map).ToList();
            return result;
        }

        public async Task<List<ReviewResponse>> GetMineAsync()
        {
            var userId = RequireUserId();
            var reviews = await LoadQuery()
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ThenByDescending(r => r.Id)
                .ToListAsync();

            return reviews.Select(Map).ToList();
        }

        public async Task<List<ReviewEligibleResponse>> GetEligibleAsync()
        {
            var userId = RequireUserId();
            var reviewedReservationIds = await _dbContext.Reviews
                .Where(r => r.UserId == userId)
                .Select(r => r.ReservationId)
                .ToListAsync();

            var reservations = await _dbContext.Reservations
                .AsNoTracking()
                .Include(r => r.Vehicle)
                .Where(r => r.UserId == userId
                    && r.Status == ReservationStatus.Completed
                    && !reviewedReservationIds.Contains(r.Id))
                .OrderByDescending(r => r.EndAt)
                .ThenByDescending(r => r.Id)
                .ToListAsync();

            return reservations.Select(r => new ReviewEligibleResponse
            {
                ReservationId = r.Id,
                VehicleId = r.VehicleId,
                VehicleName = r.Vehicle.Name,
                EndAt = r.EndAt
            }).ToList();
        }

        public async Task<ReviewResponse> CreateAsync(ReviewInsertRequest request)
        {
            var userId = RequireUserId();
            await _insertValidator.ValidateAndThrowAsync(request);

            var reservation = await _dbContext.Reservations
                .Include(r => r.Vehicle)
                .FirstOrDefaultAsync(r => r.Id == request.ReservationId);

            if (reservation == null || reservation.UserId != userId)
            {
                throw new KeyNotFoundException($"Reservation with id {request.ReservationId} not found.");
            }

            if (reservation.Status != ReservationStatus.Completed)
            {
                throw new ClinetException("A review can be sent only after the reservation is completed.");
            }

            var exists = await _dbContext.Reviews.AnyAsync(r => r.ReservationId == reservation.Id);
            if (exists)
            {
                throw new ClinetException("This reservation already has a review.");
            }

            var review = new Review
            {
                UserId = userId,
                ReservationId = reservation.Id,
                VehicleId = reservation.VehicleId,
                Rating = request.Rating,
                Comment = request.Comment.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.Reviews.Add(review);
            await _dbContext.SaveChangesAsync();

            var created = await LoadQuery().FirstAsync(r => r.Id == review.Id);
            return Map(created);
        }

        private IQueryable<Review> LoadQuery()
        {
            return _dbContext.Reviews
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.Vehicle);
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

        private void RequireAdmin()
        {
            RequireUserId();
            if (!_userAccessor.IsInRole("Admin"))
            {
                throw new ClinetException("Only an administrator can perform this action.");
            }
        }

        private static ReviewResponse Map(Review review)
        {
            return new ReviewResponse
            {
                Id = review.Id,
                UserId = review.UserId,
                UserFullName = $"{review.User.FirstName} {review.User.LastName}",
                ReservationId = review.ReservationId,
                VehicleId = review.VehicleId,
                VehicleName = review.Vehicle.Name,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt
            };
        }
    }
}
