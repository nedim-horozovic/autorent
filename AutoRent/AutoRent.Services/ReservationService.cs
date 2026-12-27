using AutoRent.Model;
using AutoRent.Model.Exceptions;
using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Services.Database;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace AutoRent.Services
{
    public class ReservationService : IReservationService
    {
        private readonly AutoRentDbContext _dbContext;
        private readonly IAuthenticatedUserAccessor _userAccessor;
        private readonly IValidator<ReservationInsertRequest> _insertValidator;

        public ReservationService(
            AutoRentDbContext dbContext,
            IAuthenticatedUserAccessor userAccessor,
            IValidator<ReservationInsertRequest> insertValidator)
        {
            _dbContext = dbContext;
            _userAccessor = userAccessor;
            _insertValidator = insertValidator;
        }

        public async Task<ReservationResponse> CreateAsync(ReservationInsertRequest request)
        {
            var userId = RequireUserId();
            await _insertValidator.ValidateAndThrowAsync(request);

            var vehicle = await _dbContext.Vehicles
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == request.VehicleId);

            if (vehicle == null)
            {
                throw new KeyNotFoundException($"Vehicle with id {request.VehicleId} not found.");
            }

            var pickupLocationId = request.PickupLocationId ?? vehicle.PickupLocationId;
            var pickupExists = await _dbContext.PickupLocations
                .AnyAsync(p => p.Id == pickupLocationId);
            if (!pickupExists)
            {
                throw new KeyNotFoundException($"Pickup location with id {pickupLocationId} not found.");
            }

            var rentalDays = ReservationPrice.CountRentalDays(request.StartAt, request.EndAt);
            var totalPrice = ReservationPrice.CalculateTotal(vehicle.DailyPrice, rentalDays);
            var createdAt = DateTime.UtcNow;

            var reservation = new Reservation
            {
                UserId = userId,
                VehicleId = vehicle.Id,
                PickupLocationId = pickupLocationId,
                StartAt = request.StartAt,
                EndAt = request.EndAt,
                DailyPrice = vehicle.DailyPrice,
                RentalDays = rentalDays,
                TotalPrice = totalPrice,
                Status = ReservationStatus.Pending,
                CreatedAt = createdAt
            };

            reservation.StatusHistory.Add(new ReservationStatusHistory
            {
                FromStatus = null,
                ToStatus = ReservationStatus.Pending,
                ChangedByUserId = userId,
                ChangedAt = createdAt
            });

            _dbContext.Reservations.Add(reservation);
            await _dbContext.SaveChangesAsync();

            return await GetByIdAsync(reservation.Id);
        }

        public async Task<ReservationResponse> GetByIdAsync(int id)
        {
            var userId = RequireUserId();
            var reservation = await _dbContext.Reservations
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.Vehicle)
                .Include(r => r.PickupLocation)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null)
            {
                throw new KeyNotFoundException($"Reservation with id {id} not found.");
            }

            if (reservation.UserId != userId && !_userAccessor.IsInRole("Admin"))
            {
                throw new KeyNotFoundException($"Reservation with id {id} not found.");
            }

            return Map(reservation);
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

        private static ReservationResponse Map(Reservation reservation)
        {
            return new ReservationResponse
            {
                Id = reservation.Id,
                UserId = reservation.UserId,
                UserFullName = $"{reservation.User.FirstName} {reservation.User.LastName}",
                VehicleId = reservation.VehicleId,
                VehicleName = reservation.Vehicle.Name,
                PickupLocationId = reservation.PickupLocationId,
                PickupLocationName = reservation.PickupLocation.Name,
                StartAt = reservation.StartAt,
                EndAt = reservation.EndAt,
                DailyPrice = reservation.DailyPrice,
                RentalDays = reservation.RentalDays,
                TotalPrice = reservation.TotalPrice,
                Currency = Currency.Code,
                Status = reservation.Status.ToString(),
                CreatedAt = reservation.CreatedAt
            };
        }
    }
}
