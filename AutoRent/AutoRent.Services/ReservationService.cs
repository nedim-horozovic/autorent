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
    public class ReservationService : IReservationService
    {
        private readonly AutoRentDbContext _dbContext;
        private readonly IAuthenticatedUserAccessor _userAccessor;
        private readonly IValidator<ReservationInsertRequest> _insertValidator;
        private readonly IValidator<ReservationRejectRequest> _rejectValidator;
        private readonly IPaymentService _paymentService;
        private readonly INotificationDispatcher _notificationDispatcher;

        public ReservationService(
            AutoRentDbContext dbContext,
            IAuthenticatedUserAccessor userAccessor,
            IValidator<ReservationInsertRequest> insertValidator,
            IValidator<ReservationRejectRequest> rejectValidator,
            IPaymentService paymentService,
            INotificationDispatcher notificationDispatcher)
        {
            _dbContext = dbContext;
            _userAccessor = userAccessor;
            _insertValidator = insertValidator;
            _rejectValidator = rejectValidator;
            _paymentService = paymentService;
            _notificationDispatcher = notificationDispatcher;
        }

        public async Task<PageResult<ReservationResponse>> GetAllAsync(ReservationSearch? search)
        {
            RequireAdmin();

            var query = _dbContext.Reservations
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.Vehicle)
                .Include(r => r.PickupLocation)
                .Include(r => r.Payment)
                .AsQueryable();

            if (search != null)
            {
                if (!string.IsNullOrWhiteSpace(search.Search))
                {
                    var text = search.Search.Trim();
                    query = query.Where(r =>
                        r.Vehicle.Name.Contains(text)
                        || r.User.Username.Contains(text)
                        || r.User.FirstName.Contains(text)
                        || r.User.LastName.Contains(text));
                }

                if (!string.IsNullOrWhiteSpace(search.Status))
                {
                    if (!Enum.TryParse<ReservationStatus>(search.Status, true, out var status)
                        || !Enum.IsDefined(status))
                    {
                        throw new ClinetException("Status must be Pending, Confirmed, Active, Completed or Cancelled.");
                    }

                    query = query.Where(r => r.Status == status);
                }

                if (search.VehicleId.HasValue)
                {
                    query = query.Where(r => r.VehicleId == search.VehicleId.Value);
                }

                if (search.UserId.HasValue)
                {
                    query = query.Where(r => r.UserId == search.UserId.Value);
                }

                if (search.DateFrom.HasValue)
                {
                    query = query.Where(r => r.EndAt >= search.DateFrom.Value);
                }

                if (search.DateTo.HasValue)
                {
                    query = query.Where(r => r.StartAt <= search.DateTo.Value);
                }
            }

            query = query.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id);

            var result = new PageResult<ReservationResponse>();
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

        public async Task<List<ReservationResponse>> GetMineAsync()
        {
            var userId = RequireUserId();
            var reservations = await _dbContext.Reservations
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.Vehicle)
                .Include(r => r.PickupLocation)
                .Include(r => r.Payment)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ThenByDescending(r => r.Id)
                .ToListAsync();

            return reservations.Select(Map).ToList();
        }

        public async Task<ReservationQuoteResponse> GetQuoteAsync(int vehicleId, DateTime startAt, DateTime endAt)
        {
            RequireUserId();

            if (endAt <= startAt)
            {
                throw new ClinetException("End date must be after the start date.");
            }

            var vehicle = await _dbContext.Vehicles
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == vehicleId);

            if (vehicle == null)
            {
                throw new KeyNotFoundException($"Vehicle with id {vehicleId} not found.");
            }

            await EnsureVehicleCanBeReservedAsync(vehicle, startAt, endAt, null);

            var rentalDays = ReservationPrice.CountRentalDays(startAt, endAt);
            return new ReservationQuoteResponse
            {
                VehicleId = vehicle.Id,
                VehicleName = vehicle.Name,
                DailyPrice = vehicle.DailyPrice,
                RentalDays = rentalDays,
                TotalPrice = ReservationPrice.CalculateTotal(vehicle.DailyPrice, rentalDays),
                Currency = Currency.Code
            };
        }

        public async Task<ReservationResponse> CreateAsync(ReservationInsertRequest request)
        {
            var userId = RequireUserId();
            await _insertValidator.ValidateAndThrowAsync(request);

            var vehicle = await _dbContext.Vehicles
                .FirstOrDefaultAsync(v => v.Id == request.VehicleId);

            if (vehicle == null)
            {
                throw new KeyNotFoundException($"Vehicle with id {request.VehicleId} not found.");
            }

            await EnsureVehicleCanBeReservedAsync(vehicle, request.StartAt, request.EndAt, null);
            await EnsureNoDuplicateOpenRequestAsync(userId, vehicle.Id, request.StartAt, request.EndAt);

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
            var reservation = await LoadReservationAsync(id);

            if (reservation.UserId != userId && !_userAccessor.IsInRole("Admin"))
            {
                throw new KeyNotFoundException($"Reservation with id {id} not found.");
            }

            return Map(reservation);
        }

        public async Task<ReservationResponse> ConfirmAsync(int id)
        {
            RequireAdmin();
            var reservation = await LoadTrackedReservationAsync(id);
            ReservationStateMachine.EnsureTransition(reservation.Status, ReservationStatus.Confirmed);

            var vehicle = await _dbContext.Vehicles.FirstAsync(v => v.Id == reservation.VehicleId);
            await EnsureVehicleCanBeReservedAsync(vehicle, reservation.StartAt, reservation.EndAt, reservation.Id);

            await ChangeStatusAsync(reservation, ReservationStatus.Confirmed, null);
            await _notificationDispatcher.SendAsync(
                reservation.UserId,
                "Reservation confirmed",
                $"{vehicle.Name} from {reservation.StartAt:yyyy-MM-dd HH:mm} to {reservation.EndAt:yyyy-MM-dd HH:mm} is confirmed.",
                "Confirmed");
            return await GetByIdAsync(id);
        }

        public async Task<ReservationResponse> RejectAsync(int id, ReservationRejectRequest request)
        {
            RequireAdmin();
            await _rejectValidator.ValidateAndThrowAsync(request);

            var reservation = await LoadTrackedReservationAsync(id);
            if (reservation.Status != ReservationStatus.Pending)
            {
                throw new ClinetException("Only a pending reservation can be rejected.");
            }

            ReservationStateMachine.EnsureTransition(reservation.Status, ReservationStatus.Cancelled);
            await ChangeStatusAsync(reservation, ReservationStatus.Cancelled, request.Reason.Trim());
            await _notificationDispatcher.SendAsync(
                reservation.UserId,
                "Reservation rejected",
                $"Reservation #{reservation.Id} was rejected. {request.Reason.Trim()}",
                "Cancelled");
            return await GetByIdAsync(id);
        }

        public async Task<ReservationResponse> CancelAsync(int id, ReservationCancelRequest request)
        {
            var userId = RequireUserId();
            var reservation = await LoadTrackedReservationAsync(id);

            if (reservation.UserId != userId && !_userAccessor.IsInRole("Admin"))
            {
                throw new KeyNotFoundException($"Reservation with id {id} not found.");
            }

            ReservationStateMachine.EnsureTransition(reservation.Status, ReservationStatus.Cancelled);

            var reason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim();
            if (reason != null && reason.Length > 500)
            {
                throw new ClinetException("Cancellation reason cannot exceed 500 characters.");
            }

            await _paymentService.RefundIfPaidAsync(reservation.Id);
            await ChangeStatusAsync(reservation, ReservationStatus.Cancelled, reason);
            await _notificationDispatcher.SendAsync(
                reservation.UserId,
                "Reservation cancelled",
                $"Reservation #{reservation.Id} was cancelled.",
                "Cancelled");
            return await GetByIdAsync(id);
        }

        public async Task<ReservationResponse> PickUpAsync(int id)
        {
            RequireAdmin();
            var reservation = await LoadTrackedReservationAsync(id);
            ReservationStateMachine.EnsureTransition(reservation.Status, ReservationStatus.Active);

            var vehicle = await _dbContext.Vehicles.FirstAsync(v => v.Id == reservation.VehicleId);
            if (vehicle.Status == VehicleStatus.InService)
            {
                throw new ClinetException("Vehicle is in service and cannot be picked up.");
            }

            vehicle.Status = VehicleStatus.Rented;
            await ChangeStatusAsync(reservation, ReservationStatus.Active, null);
            return await GetByIdAsync(id);
        }

        public async Task<ReservationResponse> CompleteAsync(int id)
        {
            RequireAdmin();
            var reservation = await LoadTrackedReservationAsync(id);
            ReservationStateMachine.EnsureTransition(reservation.Status, ReservationStatus.Completed);

            var vehicle = await _dbContext.Vehicles.FirstAsync(v => v.Id == reservation.VehicleId);
            if (vehicle.Status == VehicleStatus.Rented)
            {
                vehicle.Status = VehicleStatus.Available;
            }

            await ChangeStatusAsync(reservation, ReservationStatus.Completed, null);
            return await GetByIdAsync(id);
        }

        private async Task EnsureVehicleCanBeReservedAsync(
            Vehicle vehicle,
            DateTime startAt,
            DateTime endAt,
            int? currentReservationId)
        {
            if (vehicle.Status == VehicleStatus.InService)
            {
                throw new ClinetException("Vehicle is in service and cannot be reserved.");
            }

            var openService = await _dbContext.ServiceRecords
                .AnyAsync(r => r.VehicleId == vehicle.Id && r.Status == ServiceRecordStatus.InService);
            if (openService)
            {
                throw new ClinetException("Vehicle is in service and cannot be reserved.");
            }

            var overlapping = await _dbContext.Reservations
                .Where(r => r.VehicleId == vehicle.Id
                    && r.StartAt < endAt
                    && startAt < r.EndAt
                    && (r.Status == ReservationStatus.Pending
                        || r.Status == ReservationStatus.Confirmed
                        || r.Status == ReservationStatus.Active))
                .Where(r => currentReservationId == null || r.Id != currentReservationId.Value)
                .AnyAsync();

            if (overlapping)
            {
                throw new ClinetException("Vehicle is already reserved for the selected period.");
            }
        }

        private async Task EnsureNoDuplicateOpenRequestAsync(
            int userId,
            int vehicleId,
            DateTime startAt,
            DateTime endAt)
        {
            var duplicate = await _dbContext.Reservations.AnyAsync(r =>
                r.UserId == userId
                && r.VehicleId == vehicleId
                && r.StartAt < endAt
                && startAt < r.EndAt
                && (r.Status == ReservationStatus.Pending
                    || r.Status == ReservationStatus.Confirmed
                    || r.Status == ReservationStatus.Active));

            if (duplicate)
            {
                throw new ClinetException("You already have an open reservation for this vehicle and period.");
            }
        }

        private async Task ChangeStatusAsync(Reservation reservation, ReservationStatus toStatus, string? reason)
        {
            var userId = RequireUserId();
            var fromStatus = reservation.Status;
            reservation.Status = toStatus;
            _dbContext.ReservationStatusHistories.Add(new ReservationStatusHistory
            {
                ReservationId = reservation.Id,
                FromStatus = fromStatus,
                ToStatus = toStatus,
                ChangedByUserId = userId,
                ChangedAt = DateTime.UtcNow,
                Reason = reason
            });

            await _dbContext.SaveChangesAsync();
        }

        private async Task<Reservation> LoadReservationAsync(int id)
        {
            var reservation = await _dbContext.Reservations
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.Vehicle)
                .Include(r => r.PickupLocation)
                .Include(r => r.Payment)
                .Include(r => r.StatusHistory)
                    .ThenInclude(h => h.ChangedByUser)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null)
            {
                throw new KeyNotFoundException($"Reservation with id {id} not found.");
            }

            return reservation;
        }

        private async Task<Reservation> LoadTrackedReservationAsync(int id)
        {
            var reservation = await _dbContext.Reservations.FirstOrDefaultAsync(r => r.Id == id);
            if (reservation == null)
            {
                throw new KeyNotFoundException($"Reservation with id {id} not found.");
            }

            return reservation;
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
                IsPaid = reservation.Payment?.Status == PaymentStatus.Completed,
                CreatedAt = reservation.CreatedAt,
                StatusHistory = (reservation.StatusHistory ?? [])
                    .OrderBy(h => h.ChangedAt)
                    .ThenBy(h => h.Id)
                    .Select(h => new ReservationStatusHistoryResponse
                    {
                        Id = h.Id,
                        FromStatus = h.FromStatus?.ToString(),
                        ToStatus = h.ToStatus.ToString(),
                        ChangedByUserId = h.ChangedByUserId,
                        ChangedByUserName = $"{h.ChangedByUser.FirstName} {h.ChangedByUser.LastName}",
                        ChangedAt = h.ChangedAt,
                        Reason = h.Reason
                    })
                    .ToList()
            };
        }
    }
}
