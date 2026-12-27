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
    public class CityService : BaseCRUDService<City, CityResponse, CitySearch, CityInsertRequest, CityUpdateRequest>, ICityService
    {
        public CityService(AutoRentDbContext dbContext, IMapper mapper, IValidator<CityInsertRequest> insertValidator, IValidator<CityUpdateRequest> updateValidator)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
        }

        protected override IEnumerable<City> ApplyFilters(IEnumerable<City> query, CitySearch? search)
        {
            if (search != null)
            {
                if (!string.IsNullOrWhiteSpace(search.Name))
                {
                    query = query.Where(c => c.Name.Contains(search.Name, StringComparison.OrdinalIgnoreCase));
                }

                if (search.CountryId.HasValue)
                {
                    query = query.Where(c => c.CountryId == search.CountryId.Value);
                }

                if (search.IsActive.HasValue)
                {
                    query = query.Where(c => c.IsActive == search.IsActive.Value);
                }
            }

            return query;
        }

        protected override async Task<IQueryable<City>> IncludeRelatedEntitiesAsync(CitySearch? search, IQueryable<City> query = null!)
        {
            return await Task.FromResult(query.Include(c => c.Country));
        }

        public override async Task<CityResponse> GetByIdAsync(int id)
        {
            var entity = await _dbContext.Cities
                .AsNoTracking()
                .Include(c => c.Country)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (entity == null)
            {
                throw new KeyNotFoundException($"City with id {id} not found.");
            }

            return _mapper.Map<CityResponse>(entity);
        }

        public override async Task<CityResponse> InsertAsync(CityInsertRequest request)
        {
            await _insertValidator.ValidateAndThrowAsync(request);
            await EnsureCountryExistsAsync(request.CountryId);
            await EnsureUniqueAsync(request.Name, request.CountryId, null);
            request.Name = request.Name.Trim();

            var created = await base.InsertAsync(request);
            return await GetByIdAsync(created.Id);
        }

        public override async Task<CityResponse> UpdateAsync(int id, CityUpdateRequest request)
        {
            await _updateValidator.ValidateAndThrowAsync(request);
            await EnsureCountryExistsAsync(request.CountryId);
            await EnsureUniqueAsync(request.Name, request.CountryId, id);
            request.Name = request.Name.Trim();

            await base.UpdateAsync(id, request);
            return await GetByIdAsync(id);
        }

        public override async Task DeleteAsync(int id)
        {
            var entity = await _dbContext.Cities.FindAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"City with id {id} not found.");
            }

            if (await _dbContext.PickupLocations.AnyAsync(p => p.CityId == id))
            {
                throw new ClinetException("City cannot be deleted because it is used by one or more pickup locations.");
            }

            _dbContext.Cities.Remove(entity);
            await _dbContext.SaveChangesAsync();
        }

        private async Task EnsureCountryExistsAsync(int countryId)
        {
            if (!await _dbContext.Countries.AnyAsync(c => c.Id == countryId))
            {
                throw new ClinetException("Country was not found.");
            }
        }

        private async Task EnsureUniqueAsync(string name, int countryId, int? currentId)
        {
            var normalizedName = name.Trim();
            var nameTaken = currentId.HasValue
                ? await _dbContext.Cities.AnyAsync(c => c.CountryId == countryId && c.Name == normalizedName && c.Id != currentId.Value)
                : await _dbContext.Cities.AnyAsync(c => c.CountryId == countryId && c.Name == normalizedName);

            if (nameTaken)
            {
                throw new ClinetException($"City '{normalizedName}' already exists in the selected country.");
            }
        }
    }
}
