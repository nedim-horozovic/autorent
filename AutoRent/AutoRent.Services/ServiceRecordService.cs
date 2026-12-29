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
    public class ServiceRecordService : IServiceRecordService
    {
        private readonly AutoRentDbContext _dbContext;
        private readonly IAuthenticatedUserAccessor _userAccessor;
        private readonly IValidator<ServiceRecordInsertRequest> _insertValidator;

        public ServiceRecordService(
            AutoRentDbContext dbContext,
            IAuthenticatedUserAccessor userAccessor,
            IValidator<ServiceRecordInsertRequest> insertValidator)
        {
            _dbContext = dbContext;
            _userAccessor = userAccessor;
            _insertValidator = insertValidator;
        }

        public async Task<PageResult<ServiceRecordResponse>> GetAllAsync(ServiceRecordSearch? search)
        {
            RequireAdmin();

            var query = _dbContext.ServiceRecords
                .AsNoTracking()
                .Include(r => r.Vehicle)
                .AsQueryable();

            if (search != null)
            {
                if (!string.IsNullOrWhiteSpace(search.Search))
                {
                    var text = search.Search.Trim();
                    query = query.Where(r =>
                        r.Description.Contains(text)
                        || r.Vehicle.Name.Contains(text)
                        || r.Vehicle.RegistrationNumber.Contains(text));
                }

                if (!string.IsNullOrWhiteSpace(search.Status))
                {
                    if (!ServiceRecordStateMachine.TryParseStatus(search.Status, out var status))
                    {
                        throw new ClinetException("Status must be In Service or Completed.");
                    }

                    query = query.Where(r => r.Status == status);
                }

                if (search.VehicleId.HasValue)
                {
                    query = query.Where(r => r.VehicleId == search.VehicleId.Value);
                }
            }

            query = query.OrderByDescending(r => r.ServiceDate).ThenByDescending(r => r.Id);

            var result = new PageResult<ServiceRecordResponse>();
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

        public async Task<ServiceRecordResponse> GetByIdAsync(int id)
        {
            RequireAdmin();
            var record = await LoadQuery().FirstOrDefaultAsync(r => r.Id == id);
            if (record == null)
            {
                throw new KeyNotFoundException($"Service record with id {id} not found.");
            }

            return Map(record);
        }

        public async Task<ServiceRecordResponse> CreateAsync(ServiceRecordInsertRequest request)
        {
            RequireAdmin();
            await _insertValidator.ValidateAndThrowAsync(request);

            var vehicle = await _dbContext.Vehicles.FirstOrDefaultAsync(v => v.Id == request.VehicleId);
            if (vehicle == null)
            {
                throw new KeyNotFoundException($"Vehicle with id {request.VehicleId} not found.");
            }

            if (vehicle.Status == VehicleStatus.Rented)
            {
                throw new ClinetException("A rented vehicle cannot be sent to service.");
            }

            var openRecord = await _dbContext.ServiceRecords
                .AnyAsync(r => r.VehicleId == vehicle.Id && r.Status == ServiceRecordStatus.InService);
            if (openRecord)
            {
                throw new ClinetException("This vehicle already has an open service record.");
            }

            var record = new ServiceRecord
            {
                VehicleId = vehicle.Id,
                ServiceDate = request.ServiceDate.Date,
                Description = request.Description.Trim(),
                Status = ServiceRecordStatus.InService,
                CreatedAt = DateTime.UtcNow
            };

            vehicle.Status = VehicleStatus.InService;
            _dbContext.ServiceRecords.Add(record);
            await _dbContext.SaveChangesAsync();

            return await GetByIdAsync(record.Id);
        }

        public async Task<ServiceRecordResponse> CompleteAsync(int id)
        {
            RequireAdmin();
            var record = await _dbContext.ServiceRecords
                .Include(r => r.Vehicle)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (record == null)
            {
                throw new KeyNotFoundException($"Service record with id {id} not found.");
            }

            ServiceRecordStateMachine.EnsureTransition(record.Status, ServiceRecordStatus.Completed);
            record.Status = ServiceRecordStatus.Completed;
            record.UpdatedAt = DateTime.UtcNow;

            var otherOpen = await _dbContext.ServiceRecords
                .AnyAsync(r => r.VehicleId == record.VehicleId
                    && r.Id != record.Id
                    && r.Status == ServiceRecordStatus.InService);
            if (!otherOpen && record.Vehicle.Status != VehicleStatus.Rented)
            {
                record.Vehicle.Status = VehicleStatus.Available;
            }

            await _dbContext.SaveChangesAsync();
            return await GetByIdAsync(id);
        }

        private IQueryable<ServiceRecord> LoadQuery()
        {
            return _dbContext.ServiceRecords
                .AsNoTracking()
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

        private static ServiceRecordResponse Map(ServiceRecord record)
        {
            return new ServiceRecordResponse
            {
                Id = record.Id,
                VehicleId = record.VehicleId,
                VehicleName = record.Vehicle.Name,
                RegistrationNumber = record.Vehicle.RegistrationNumber,
                ServiceDate = record.ServiceDate,
                Description = record.Description,
                Status = ServiceRecordStateMachine.Format(record.Status),
                CreatedAt = record.CreatedAt,
                UpdatedAt = record.UpdatedAt
            };
        }
    }
}
