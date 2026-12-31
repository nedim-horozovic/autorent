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
    public class DamageReportService : IDamageReportService
    {
        private readonly AutoRentDbContext _dbContext;
        private readonly IAuthenticatedUserAccessor _userAccessor;
        private readonly IValidator<DamageReportInsertRequest> _insertValidator;
        private readonly INotificationDispatcher _notificationDispatcher;

        public DamageReportService(
            AutoRentDbContext dbContext,
            IAuthenticatedUserAccessor userAccessor,
            IValidator<DamageReportInsertRequest> insertValidator,
            INotificationDispatcher notificationDispatcher)
        {
            _dbContext = dbContext;
            _userAccessor = userAccessor;
            _insertValidator = insertValidator;
            _notificationDispatcher = notificationDispatcher;
        }

        public async Task<PageResult<DamageReportResponse>> GetAllAsync(DamageReportSearch? search)
        {
            RequireAdmin();

            var query = _dbContext.DamageReports
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.AssignedToUser)
                .Include(r => r.Reservation)
                    .ThenInclude(r => r.Vehicle)
                .Include(r => r.Photos)
                .AsQueryable();

            if (search != null)
            {
                if (!string.IsNullOrWhiteSpace(search.Search))
                {
                    var text = search.Search.Trim();
                    query = query.Where(r =>
                        r.Description.Contains(text)
                        || r.User.Username.Contains(text)
                        || r.User.FirstName.Contains(text)
                        || r.User.LastName.Contains(text)
                        || r.Reservation.Vehicle.Name.Contains(text)
                        || r.Reservation.Vehicle.RegistrationNumber.Contains(text));
                }

                if (!string.IsNullOrWhiteSpace(search.Status))
                {
                    if (!DamageReportStateMachine.TryParseStatus(search.Status, out var status))
                    {
                        throw new ClinetException("Status must be Received, In progress or Resolved.");
                    }

                    query = query.Where(r => r.Status == status);
                }

                if (!string.IsNullOrWhiteSpace(search.Type))
                {
                    if (!DamageReportStateMachine.TryParseType(search.Type, out var type))
                    {
                        throw new ClinetException("Type must be Malfunction, Physical damage or Functional issue.");
                    }

                    query = query.Where(r => r.Type == type);
                }

                if (search.UserId.HasValue)
                {
                    query = query.Where(r => r.UserId == search.UserId.Value);
                }

                if (search.ReservationId.HasValue)
                {
                    query = query.Where(r => r.ReservationId == search.ReservationId.Value);
                }

                if (search.VehicleId.HasValue)
                {
                    query = query.Where(r => r.Reservation.VehicleId == search.VehicleId.Value);
                }
            }

            query = query.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id);

            var result = new PageResult<DamageReportResponse>();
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

        public async Task<List<DamageReportResponse>> GetMineAsync()
        {
            var userId = RequireUserId();
            var reports = await LoadQuery()
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ThenByDescending(r => r.Id)
                .ToListAsync();

            return reports.Select(Map).ToList();
        }

        public async Task<DamageReportResponse> GetByIdAsync(int id)
        {
            var report = await LoadReportAsync(id);
            EnsureCanAccess(report);
            return Map(report);
        }

        public async Task<DamageReportResponse> CreateAsync(DamageReportInsertRequest request)
        {
            var userId = RequireUserId();
            await _insertValidator.ValidateAndThrowAsync(request);
            DamageReportStateMachine.TryParseType(request.Type, out var type);

            var reservation = await _dbContext.Reservations
                .FirstOrDefaultAsync(r => r.Id == request.ReservationId);

            if (reservation == null || reservation.UserId != userId)
            {
                throw new KeyNotFoundException($"Reservation with id {request.ReservationId} not found.");
            }

            if (reservation.Status != ReservationStatus.Active && reservation.Status != ReservationStatus.Completed)
            {
                throw new ClinetException("A damage report can be sent only for an active or completed reservation.");
            }

            var report = new DamageReport
            {
                UserId = userId,
                ReservationId = reservation.Id,
                Type = type,
                Description = request.Description.Trim(),
                Status = DamageReportStatus.Received,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.DamageReports.Add(report);
            await _dbContext.SaveChangesAsync();

            return await GetByIdAsync(report.Id);
        }

        public async Task<List<DamageReportPhotoResponse>> GetPhotosAsync(int id)
        {
            var report = await LoadReportAsync(id);
            EnsureCanAccess(report);

            return report.Photos
                .OrderBy(p => p.Id)
                .Select(MapPhoto)
                .ToList();
        }

        public async Task<DamageReportPhotoContentResponse> GetPhotoContentAsync(int id, int photoId)
        {
            var report = await LoadReportAsync(id);
            EnsureCanAccess(report);

            var photo = report.Photos.FirstOrDefault(p => p.Id == photoId);
            if (photo == null)
            {
                throw new KeyNotFoundException($"Photo with id {photoId} not found.");
            }

            return new DamageReportPhotoContentResponse
            {
                Id = photo.Id,
                DamageReportId = photo.DamageReportId,
                FileName = photo.FileName,
                ContentType = photo.ContentType,
                Base64Content = photo.Base64Content
            };
        }

        public async Task<DamageReportPhotoResponse> UploadPhotoAsync(int id, string fileName, string? contentType, byte[] content)
        {
            var userId = RequireUserId();
            var report = await _dbContext.DamageReports
                .Include(r => r.Photos)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (report == null || (report.UserId != userId && !_userAccessor.IsInRole("Admin")))
            {
                throw new KeyNotFoundException($"Damage report with id {id} not found.");
            }

            if (report.UserId != userId)
            {
                throw new ClinetException("Only the customer who sent the report can add photos.");
            }

            if (report.Status == DamageReportStatus.Resolved)
            {
                throw new ClinetException("Photos cannot be added to a resolved damage report.");
            }

            var normalizedType = VehicleImageRules.ValidateAndNormalize(fileName, contentType, content);
            var photo = new DamageReportPhoto
            {
                DamageReportId = report.Id,
                FileName = fileName.Trim(),
                ContentType = normalizedType,
                Base64Content = Convert.ToBase64String(content),
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.DamageReportPhotos.Add(photo);
            report.UpdatedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();

            return MapPhoto(photo);
        }

        public async Task<DamageReportResponse> StartAsync(int id)
        {
            RequireAdmin();
            var report = await LoadTrackedReportAsync(id);
            DamageReportStateMachine.EnsureTransition(report.Status, DamageReportStatus.InProgress);
            report.Status = DamageReportStatus.InProgress;
            report.AssignedToUserId ??= RequireUserId();
            report.UpdatedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();
            await _notificationDispatcher.SendAsync(
                report.UserId,
                "Damage report updated",
                $"Your damage report #{report.Id} is now in progress.",
                "In progress");
            return await GetByIdAsync(id);
        }

        public async Task<DamageReportResponse> AssignAsync(int id, DamageReportAssignRequest request)
        {
            RequireAdmin();
            var report = await LoadTrackedReportAsync(id);
            if (report.Status == DamageReportStatus.Resolved)
            {
                throw new ClinetException("A resolved damage report cannot be assigned.");
            }

            var assignedUserId = request.UserId ?? RequireUserId();
            var isAdmin = await _dbContext.UserRoles
                .AnyAsync(ur => ur.UserId == assignedUserId && ur.Role.Name == "Admin");
            if (!isAdmin)
            {
                throw new ClinetException("A damage report can be assigned only to an administrator.");
            }

            report.AssignedToUserId = assignedUserId;
            report.UpdatedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();
            return await GetByIdAsync(id);
        }

        public async Task<DamageReportResponse> ResolveAsync(int id)
        {
            RequireAdmin();
            var report = await LoadTrackedReportAsync(id);
            DamageReportStateMachine.EnsureTransition(report.Status, DamageReportStatus.Resolved);
            report.Status = DamageReportStatus.Resolved;
            report.UpdatedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();
            await _notificationDispatcher.SendAsync(
                report.UserId,
                "Damage report updated",
                $"Your damage report #{report.Id} was resolved.",
                "Resolved");
            return await GetByIdAsync(id);
        }

        private IQueryable<DamageReport> LoadQuery()
        {
            return _dbContext.DamageReports
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.AssignedToUser)
                .Include(r => r.Reservation)
                    .ThenInclude(r => r.Vehicle)
                .Include(r => r.Photos);
        }

        private async Task<DamageReport> LoadReportAsync(int id)
        {
            var report = await LoadQuery().FirstOrDefaultAsync(r => r.Id == id);
            if (report == null)
            {
                throw new KeyNotFoundException($"Damage report with id {id} not found.");
            }

            return report;
        }

        private async Task<DamageReport> LoadTrackedReportAsync(int id)
        {
            var report = await _dbContext.DamageReports.FirstOrDefaultAsync(r => r.Id == id);
            if (report == null)
            {
                throw new KeyNotFoundException($"Damage report with id {id} not found.");
            }

            return report;
        }

        private void EnsureCanAccess(DamageReport report)
        {
            var userId = RequireUserId();
            if (report.UserId != userId && !_userAccessor.IsInRole("Admin"))
            {
                throw new KeyNotFoundException($"Damage report with id {report.Id} not found.");
            }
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

        private static DamageReportResponse Map(DamageReport report)
        {
            var photos = (report.Photos ?? [])
                .OrderBy(p => p.Id)
                .Select(MapPhoto)
                .ToList();

            return new DamageReportResponse
            {
                Id = report.Id,
                UserId = report.UserId,
                UserFullName = $"{report.User.FirstName} {report.User.LastName}",
                ReservationId = report.ReservationId,
                VehicleId = report.Reservation.VehicleId,
                VehicleName = report.Reservation.Vehicle.Name,
                Type = DamageReportStateMachine.Format(report.Type),
                Description = report.Description,
                Status = DamageReportStateMachine.Format(report.Status),
                CreatedAt = report.CreatedAt,
                UpdatedAt = report.UpdatedAt,
                AssignedToUserId = report.AssignedToUserId,
                AssignedToUserName = report.AssignedToUser == null
                    ? null
                    : $"{report.AssignedToUser.FirstName} {report.AssignedToUser.LastName}",
                PhotoCount = photos.Count,
                Photos = photos
            };
        }

        private static DamageReportPhotoResponse MapPhoto(DamageReportPhoto photo)
        {
            return new DamageReportPhotoResponse
            {
                Id = photo.Id,
                DamageReportId = photo.DamageReportId,
                FileName = photo.FileName,
                ContentType = photo.ContentType
            };
        }
    }
}
