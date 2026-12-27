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
    public class CountryService : BaseCRUDService<Country, CountryResponse, CountrySearch, CountryInsertRequest, CountryUpdateRequest>, ICountryService
    {
        public CountryService(AutoRentDbContext dbContext, IMapper mapper, IValidator<CountryInsertRequest> insertValidator, IValidator<CountryUpdateRequest> updateValidator)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
        }

        protected override IEnumerable<Country> ApplyFilters(IEnumerable<Country> query, CountrySearch? search)
        {
            if (search != null)
            {
                if (!string.IsNullOrWhiteSpace(search.Name))
                {
                    query = query.Where(c => c.Name.Contains(search.Name, StringComparison.OrdinalIgnoreCase));
                }

                if (!string.IsNullOrWhiteSpace(search.Code))
                {
                    query = query.Where(c => c.Code.Contains(search.Code, StringComparison.OrdinalIgnoreCase));
                }

                if (search.IsActive.HasValue)
                {
                    query = query.Where(c => c.IsActive == search.IsActive.Value);
                }
            }

            return query;
        }

        public override async Task<CountryResponse> InsertAsync(CountryInsertRequest request)
        {
            await _insertValidator.ValidateAndThrowAsync(request);
            await EnsureUniqueAsync(request.Name, request.Code, null);
            request.Code = request.Code.Trim().ToUpperInvariant();
            request.Name = request.Name.Trim();
            return await base.InsertAsync(request);
        }

        public override async Task<CountryResponse> UpdateAsync(int id, CountryUpdateRequest request)
        {
            await _updateValidator.ValidateAndThrowAsync(request);
            await EnsureUniqueAsync(request.Name, request.Code, id);
            request.Code = request.Code.Trim().ToUpperInvariant();
            request.Name = request.Name.Trim();
            return await base.UpdateAsync(id, request);
        }

        public override async Task DeleteAsync(int id)
        {
            var entity = await _dbContext.Countries.FindAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"Country with id {id} not found.");
            }

            if (await _dbContext.Cities.AnyAsync(c => c.CountryId == id))
            {
                throw new ClinetException("Country cannot be deleted because it is used by one or more cities.");
            }

            _dbContext.Countries.Remove(entity);
            await _dbContext.SaveChangesAsync();
        }

        private async Task EnsureUniqueAsync(string name, string code, int? currentId)
        {
            var normalizedName = name.Trim();
            var normalizedCode = code.Trim();

            var nameTaken = currentId.HasValue
                ? await _dbContext.Countries.AnyAsync(c => c.Name == normalizedName && c.Id != currentId.Value)
                : await _dbContext.Countries.AnyAsync(c => c.Name == normalizedName);

            if (nameTaken)
            {
                throw new ClinetException($"Country '{normalizedName}' already exists.");
            }

            var codeTaken = currentId.HasValue
                ? await _dbContext.Countries.AnyAsync(c => c.Code == normalizedCode && c.Id != currentId.Value)
                : await _dbContext.Countries.AnyAsync(c => c.Code == normalizedCode);

            if (codeTaken)
            {
                throw new ClinetException($"Country code '{normalizedCode.ToUpperInvariant()}' already exists.");
            }
        }
    }
}
