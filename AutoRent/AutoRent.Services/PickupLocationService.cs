using AutoRent.Model.Exceptions;
using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;
using AutoRent.Services.Database;
using FluentValidation;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace AutoRent.Services
{
    public class PickupLocationService : BaseCRUDService<PickupLocation, PickupLocationResponse, PickupLocationSearch, PickupLocationInsertRequest, PickupLocationUpdateRequest>, IPickupLocationService
    {
        public PickupLocationService(AutoRentDbContext dbContext, IMapper mapper, IValidator<PickupLocationInsertRequest> insertValidator, IValidator<PickupLocationUpdateRequest> updateValidator)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
        }

        protected override IEnumerable<PickupLocation> ApplyFilters(IEnumerable<PickupLocation> query, PickupLocationSearch? search)
        {
            if (search != null)
            {
                if (!string.IsNullOrWhiteSpace(search.Name))
                {
                    query = query.Where(p => p.Name.Contains(search.Name, StringComparison.OrdinalIgnoreCase));
                }

                if (search.CityId.HasValue)
                {
                    query = query.Where(p => p.CityId == search.CityId.Value);
                }

                if (search.IsActive.HasValue)
                {
                    query = query.Where(p => p.IsActive == search.IsActive.Value);
                }
            }

            return query;
        }

        protected override async Task<IQueryable<PickupLocation>> IncludeRelatedEntitiesAsync(PickupLocationSearch? search, IQueryable<PickupLocation> query = null!)
        {
            return await Task.FromResult(query.Include(p => p.City).ThenInclude(c => c.Country));
        }

        public override async Task<PickupLocationResponse> GetByIdAsync(int id)
        {
            var entity = await _dbContext.PickupLocations
                .AsNoTracking()
                .Include(p => p.City)
                .ThenInclude(c => c.Country)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (entity == null)
            {
                throw new KeyNotFoundException($"Pickup location with id {id} not found.");
            }

            return _mapper.Map<PickupLocationResponse>(entity);
        }

        public override async Task<PickupLocationResponse> InsertAsync(PickupLocationInsertRequest request)
        {
            await _insertValidator.ValidateAndThrowAsync(request);
            await EnsureCityExistsAsync(request.CityId);
            await EnsureUniqueAsync(request.Name, null);
            request.Name = request.Name.Trim();
            request.Address = request.Address.Trim();

            var created = await base.InsertAsync(request);
            return await GetByIdAsync(created.Id);
        }

        public override async Task<PickupLocationResponse> UpdateAsync(int id, PickupLocationUpdateRequest request)
        {
            await _updateValidator.ValidateAndThrowAsync(request);
            await EnsureCityExistsAsync(request.CityId);
            await EnsureUniqueAsync(request.Name, id);
            request.Name = request.Name.Trim();
            request.Address = request.Address.Trim();

            await base.UpdateAsync(id, request);
            return await GetByIdAsync(id);
        }

        public override async Task DeleteAsync(int id)
        {
            var entity = await _dbContext.PickupLocations.FindAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"Pickup location with id {id} not found.");
            }

            if (await _dbContext.Vehicles.AnyAsync(v => v.PickupLocationId == id))
            {
                throw new ClinetException("Pickup location cannot be deleted because it is used by one or more vehicles.");
            }

            _dbContext.PickupLocations.Remove(entity);
            await _dbContext.SaveChangesAsync();
        }

        private async Task EnsureCityExistsAsync(int cityId)
        {
            if (!await _dbContext.Cities.AnyAsync(c => c.Id == cityId))
            {
                throw new ClinetException("City was not found.");
            }
        }

        private async Task EnsureUniqueAsync(string name, int? currentId)
        {
            var normalizedName = name.Trim();
            var nameTaken = currentId.HasValue
                ? await _dbContext.PickupLocations.AnyAsync(p => p.Name == normalizedName && p.Id != currentId.Value)
                : await _dbContext.PickupLocations.AnyAsync(p => p.Name == normalizedName);

            if (nameTaken)
            {
                throw new ClinetException($"Pickup location '{normalizedName}' already exists.");
            }
        }
    }
}
