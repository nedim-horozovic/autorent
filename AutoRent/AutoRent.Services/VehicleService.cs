using AutoRent.Model;
using AutoRent.Model.Exceptions;
using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;
using AutoRent.Services.Database;
using FluentValidation;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace AutoRent.Services
{
    public class VehicleService : BaseCRUDService<Vehicle, VehicleResponse, VehicleSearch, VehicleInsertRequest, VehicleUpdateRequest>, IVehicleService
    {
        public VehicleService(AutoRentDbContext dbContext, IMapper mapper, IValidator<VehicleInsertRequest> insertValidator, IValidator<VehicleUpdateRequest> updateValidator)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
        }

        protected override IEnumerable<Vehicle> ApplyFilters(IEnumerable<Vehicle> query, VehicleSearch? search)
        {
            if (search != null)
            {
                if (!string.IsNullOrWhiteSpace(search.Search))
                {
                    query = query.Where(v =>
                        v.Name.Contains(search.Search, StringComparison.OrdinalIgnoreCase)
                        || v.RegistrationNumber.Contains(search.Search, StringComparison.OrdinalIgnoreCase));
                }

                if (search.CategoryId.HasValue)
                {
                    query = query.Where(v => v.CategoryId == search.CategoryId.Value);
                }

                if (!string.IsNullOrWhiteSpace(search.Status))
                {
                    if (!Enum.TryParse<VehicleStatus>(search.Status, true, out var status))
                    {
                        throw new ClinetException("Status must be Available, Rented or InService.");
                    }

                    query = query.Where(v => v.Status == status);
                }

                if (search.PickupLocationId.HasValue)
                {
                    query = query.Where(v => v.PickupLocationId == search.PickupLocationId.Value);
                }

                if (search.MinDailyPrice.HasValue && search.MaxDailyPrice.HasValue
                    && search.MinDailyPrice.Value > search.MaxDailyPrice.Value)
                {
                    throw new ClinetException("Minimum price cannot be greater than maximum price.");
                }

                if (search.MinDailyPrice.HasValue)
                {
                    query = query.Where(v => v.DailyPrice >= search.MinDailyPrice.Value);
                }

                if (search.MaxDailyPrice.HasValue)
                {
                    query = query.Where(v => v.DailyPrice <= search.MaxDailyPrice.Value);
                }
            }

            return query;
        }

        protected override async Task<IQueryable<Vehicle>> IncludeRelatedEntitiesAsync(VehicleSearch? search, IQueryable<Vehicle> query = null!)
        {
            return await Task.FromResult(query
                .Include(v => v.Category)
                .Include(v => v.FuelType)
                .Include(v => v.TransmissionType)
                .Include(v => v.PickupLocation)
                .ThenInclude(p => p.City));
        }

        public override async Task<PageResult<VehicleResponse>> GetAllAsync(VehicleSearch? search = null)
        {
            search ??= new VehicleSearch();

            IEnumerable<Vehicle> query = _dbContext.Vehicles;
            query = await IncludeRelatedEntitiesAsync(search, query.AsQueryable());
            query = ApplyFilters(query, search);

            int? totalCount = null;
            if (search.IncludeTotalCount ?? false)
            {
                totalCount = query.Count();
            }

            if (!string.IsNullOrWhiteSpace(search.SortBy))
            {
                query = query.AsQueryable().OrderBy(search.SortBy);
            }

            if (search.Page.HasValue)
            {
                query = query.Skip((search.Page.Value - 1) * search.PageSize!.Value);
            }

            if (search.PageSize.HasValue)
            {
                query = query.Take(search.PageSize.Value);
            }

            var vehicles = query.ToList();
            var vehicleIds = vehicles.Select(v => v.Id).ToList();
            var primaryImages = await _dbContext.VehicleImages
                .AsNoTracking()
                .Where(i => vehicleIds.Contains(i.VehicleId) && i.IsPrimary)
                .Select(i => new { i.VehicleId, i.Id })
                .ToListAsync();

            var items = vehicles.Select(vehicle =>
            {
                var response = MapVehicle(vehicle);
                response.PrimaryImageId = primaryImages.FirstOrDefault(i => i.VehicleId == vehicle.Id)?.Id;
                return response;
            }).ToList();

            return new PageResult<VehicleResponse>
            {
                Items = items,
                TotalCount = totalCount
            };
        }

        public override async Task<VehicleResponse> GetByIdAsync(int id)
        {
            var entity = await LoadVehicleAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"Vehicle with id {id} not found.");
            }

            var response = MapVehicle(entity);
            var images = await GetImageMetadataAsync(id);
            response.Images = images;
            response.PrimaryImageId = images.FirstOrDefault(i => i.IsPrimary)?.Id ?? images.FirstOrDefault()?.Id;
            return response;
        }

        public override async Task<VehicleResponse> InsertAsync(VehicleInsertRequest request)
        {
            await _insertValidator.ValidateAndThrowAsync(request);
            await EnsureReferencesExistAsync(request.CategoryId, request.FuelTypeId, request.TransmissionTypeId, request.PickupLocationId);
            await EnsureUniqueRegistrationAsync(request.RegistrationNumber, null);
            Normalize(request);

            var created = await base.InsertAsync(request);
            return await GetByIdAsync(created.Id);
        }

        public override async Task<VehicleResponse> UpdateAsync(int id, VehicleUpdateRequest request)
        {
            await _updateValidator.ValidateAndThrowAsync(request);
            await EnsureReferencesExistAsync(request.CategoryId, request.FuelTypeId, request.TransmissionTypeId, request.PickupLocationId);
            await EnsureUniqueRegistrationAsync(request.RegistrationNumber, id);
            Normalize(request);

            if (ParseStatus(request.Status) != VehicleStatus.InService)
            {
                var openService = await _dbContext.ServiceRecords
                    .AnyAsync(r => r.VehicleId == id && r.Status == ServiceRecordStatus.InService);
                if (openService)
                {
                    throw new ClinetException("Vehicle status cannot change while a service record is open.");
                }
            }

            await base.UpdateAsync(id, request);
            return await GetByIdAsync(id);
        }

        public override async Task DeleteAsync(int id)
        {
            var entity = await _dbContext.Vehicles.FindAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"Vehicle with id {id} not found.");
            }

            _dbContext.Vehicles.Remove(entity);
            await _dbContext.SaveChangesAsync();
        }

        protected override Vehicle MapInsertRequestToEntity(VehicleInsertRequest request)
        {
            return new Vehicle
            {
                Name = request.Name,
                Description = request.Description,
                CategoryId = request.CategoryId,
                DailyPrice = request.DailyPrice,
                RegistrationNumber = request.RegistrationNumber,
                FuelTypeId = request.FuelTypeId,
                TransmissionTypeId = request.TransmissionTypeId,
                Seats = request.Seats,
                CapacityKg = request.CapacityKg,
                Status = ParseStatus(request.Status),
                PickupLocationId = request.PickupLocationId
            };
        }

        protected override void MapUpdateRequestToEntity(VehicleUpdateRequest request, Vehicle entity)
        {
            entity.Name = request.Name;
            entity.Description = request.Description;
            entity.CategoryId = request.CategoryId;
            entity.DailyPrice = request.DailyPrice;
            entity.RegistrationNumber = request.RegistrationNumber;
            entity.FuelTypeId = request.FuelTypeId;
            entity.TransmissionTypeId = request.TransmissionTypeId;
            entity.Seats = request.Seats;
            entity.CapacityKg = request.CapacityKg;
            entity.Status = ParseStatus(request.Status);
            entity.PickupLocationId = request.PickupLocationId;
        }

        public async Task<List<VehicleImageResponse>> GetImagesAsync(int vehicleId)
        {
            await EnsureVehicleExistsAsync(vehicleId);
            return await GetImageMetadataAsync(vehicleId);
        }

        public async Task<VehicleImageContentResponse> GetImageContentAsync(int vehicleId, int imageId)
        {
            var image = await _dbContext.VehicleImages
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == imageId && i.VehicleId == vehicleId);

            if (image == null)
            {
                throw new KeyNotFoundException($"Vehicle image with id {imageId} not found.");
            }

            return new VehicleImageContentResponse
            {
                Id = image.Id,
                VehicleId = image.VehicleId,
                FileName = image.FileName,
                ContentType = image.ContentType,
                IsPrimary = image.IsPrimary,
                Base64Content = image.Base64Content
            };
        }

        public async Task<VehicleImageResponse> UploadImageAsync(int vehicleId, string fileName, string? contentType, byte[] content, bool isPrimary)
        {
            await EnsureVehicleExistsAsync(vehicleId);
            var normalizedType = VehicleImageRules.ValidateAndNormalize(fileName, contentType, content);

            var hasImages = await _dbContext.VehicleImages.AnyAsync(i => i.VehicleId == vehicleId);
            var makePrimary = isPrimary || !hasImages;

            if (makePrimary)
            {
                var currentPrimary = await _dbContext.VehicleImages
                    .Where(i => i.VehicleId == vehicleId && i.IsPrimary)
                    .ToListAsync();

                foreach (var image in currentPrimary)
                {
                    image.IsPrimary = false;
                }
            }

            var entity = new VehicleImage
            {
                VehicleId = vehicleId,
                FileName = fileName.Trim(),
                ContentType = normalizedType,
                Base64Content = Convert.ToBase64String(content),
                IsPrimary = makePrimary,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.VehicleImages.Add(entity);
            await _dbContext.SaveChangesAsync();

            return new VehicleImageResponse
            {
                Id = entity.Id,
                VehicleId = entity.VehicleId,
                FileName = entity.FileName,
                ContentType = entity.ContentType,
                IsPrimary = entity.IsPrimary
            };
        }

        public async Task SetPrimaryImageAsync(int vehicleId, int imageId)
        {
            await EnsureVehicleExistsAsync(vehicleId);

            var images = await _dbContext.VehicleImages
                .Where(i => i.VehicleId == vehicleId)
                .ToListAsync();

            var selected = images.FirstOrDefault(i => i.Id == imageId);
            if (selected == null)
            {
                throw new KeyNotFoundException($"Vehicle image with id {imageId} not found.");
            }

            foreach (var image in images)
            {
                image.IsPrimary = image.Id == imageId;
            }

            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteImageAsync(int vehicleId, int imageId)
        {
            var image = await _dbContext.VehicleImages
                .FirstOrDefaultAsync(i => i.Id == imageId && i.VehicleId == vehicleId);

            if (image == null)
            {
                throw new KeyNotFoundException($"Vehicle image with id {imageId} not found.");
            }

            var wasPrimary = image.IsPrimary;
            _dbContext.VehicleImages.Remove(image);
            await _dbContext.SaveChangesAsync();

            if (wasPrimary)
            {
                var nextImage = await _dbContext.VehicleImages
                    .Where(i => i.VehicleId == vehicleId)
                    .OrderBy(i => i.Id)
                    .FirstOrDefaultAsync();

                if (nextImage != null)
                {
                    nextImage.IsPrimary = true;
                    await _dbContext.SaveChangesAsync();
                }
            }
        }

        private async Task<Vehicle?> LoadVehicleAsync(int id)
        {
            return await _dbContext.Vehicles
                .AsNoTracking()
                .Include(v => v.Category)
                .Include(v => v.FuelType)
                .Include(v => v.TransmissionType)
                .Include(v => v.PickupLocation)
                .ThenInclude(p => p.City)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        private async Task<List<VehicleImageResponse>> GetImageMetadataAsync(int vehicleId)
        {
            return await _dbContext.VehicleImages
                .AsNoTracking()
                .Where(i => i.VehicleId == vehicleId)
                .OrderByDescending(i => i.IsPrimary)
                .ThenBy(i => i.Id)
                .Select(i => new VehicleImageResponse
                {
                    Id = i.Id,
                    VehicleId = i.VehicleId,
                    FileName = i.FileName,
                    ContentType = i.ContentType,
                    IsPrimary = i.IsPrimary
                })
                .ToListAsync();
        }

        private static VehicleResponse MapVehicle(Vehicle vehicle)
        {
            return new VehicleResponse
            {
                Id = vehicle.Id,
                Name = vehicle.Name,
                Description = vehicle.Description,
                CategoryId = vehicle.CategoryId,
                CategoryName = vehicle.Category?.Name ?? string.Empty,
                DailyPrice = vehicle.DailyPrice,
                Currency = Currency.Code,
                RegistrationNumber = vehicle.RegistrationNumber,
                FuelTypeId = vehicle.FuelTypeId,
                FuelTypeName = vehicle.FuelType?.Name ?? string.Empty,
                TransmissionTypeId = vehicle.TransmissionTypeId,
                TransmissionTypeName = vehicle.TransmissionType?.Name ?? string.Empty,
                Seats = vehicle.Seats,
                CapacityKg = vehicle.CapacityKg,
                Status = vehicle.Status.ToString(),
                PickupLocationId = vehicle.PickupLocationId,
                PickupLocationName = vehicle.PickupLocation?.Name ?? string.Empty,
                CityName = vehicle.PickupLocation?.City?.Name ?? string.Empty
            };
        }

        private async Task EnsureVehicleExistsAsync(int vehicleId)
        {
            if (!await _dbContext.Vehicles.AnyAsync(v => v.Id == vehicleId))
            {
                throw new KeyNotFoundException($"Vehicle with id {vehicleId} not found.");
            }
        }

        private async Task EnsureReferencesExistAsync(int categoryId, int fuelTypeId, int transmissionTypeId, int pickupLocationId)
        {
            if (!await _dbContext.VehicleCategories.AnyAsync(c => c.Id == categoryId))
            {
                throw new ClinetException("Category was not found.");
            }

            if (!await _dbContext.FuelTypes.AnyAsync(f => f.Id == fuelTypeId))
            {
                throw new ClinetException("Fuel type was not found.");
            }

            if (!await _dbContext.TransmissionTypes.AnyAsync(t => t.Id == transmissionTypeId))
            {
                throw new ClinetException("Transmission type was not found.");
            }

            if (!await _dbContext.PickupLocations.AnyAsync(p => p.Id == pickupLocationId))
            {
                throw new ClinetException("Pickup location was not found.");
            }
        }

        private async Task EnsureUniqueRegistrationAsync(string registrationNumber, int? currentId)
        {
            var normalized = registrationNumber.Trim().ToUpperInvariant();
            var taken = currentId.HasValue
                ? await _dbContext.Vehicles.AnyAsync(v => v.RegistrationNumber == normalized && v.Id != currentId.Value)
                : await _dbContext.Vehicles.AnyAsync(v => v.RegistrationNumber == normalized);

            if (taken)
            {
                throw new ClinetException($"Vehicle with registration '{normalized}' already exists.");
            }
        }

        private static void Normalize(VehicleInsertRequest request)
        {
            request.Name = request.Name.Trim();
            request.Description = request.Description?.Trim() ?? string.Empty;
            request.RegistrationNumber = request.RegistrationNumber.Trim().ToUpperInvariant();
            request.Status = ParseStatus(request.Status).ToString();
        }

        private static void Normalize(VehicleUpdateRequest request)
        {
            request.Name = request.Name.Trim();
            request.Description = request.Description?.Trim() ?? string.Empty;
            request.RegistrationNumber = request.RegistrationNumber.Trim().ToUpperInvariant();
            request.Status = ParseStatus(request.Status).ToString();
        }

        private static VehicleStatus ParseStatus(string status)
        {
            if (!Enum.TryParse<VehicleStatus>(status, true, out var parsed))
            {
                throw new ClinetException("Status must be Available, Rented or InService.");
            }

            return parsed;
        }
    }
}
