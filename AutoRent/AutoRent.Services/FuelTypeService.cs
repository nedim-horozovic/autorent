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
    public class FuelTypeService : BaseCRUDService<FuelType, FuelTypeResponse, FuelTypeSearch, FuelTypeInsertRequest, FuelTypeUpdateRequest>, IFuelTypeService
    {
        public FuelTypeService(AutoRentDbContext dbContext, IMapper mapper, IValidator<FuelTypeInsertRequest> insertValidator, IValidator<FuelTypeUpdateRequest> updateValidator)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
        }

        protected override IEnumerable<FuelType> ApplyFilters(IEnumerable<FuelType> query, FuelTypeSearch? search)
        {
            if (search != null)
            {
                if (!string.IsNullOrWhiteSpace(search.Name))
                {
                    query = query.Where(f => f.Name.Contains(search.Name, StringComparison.OrdinalIgnoreCase));
                }

                if (search.IsActive.HasValue)
                {
                    query = query.Where(f => f.IsActive == search.IsActive.Value);
                }
            }

            return query;
        }

        public override async Task<FuelTypeResponse> InsertAsync(FuelTypeInsertRequest request)
        {
            await _insertValidator.ValidateAndThrowAsync(request);
            await EnsureUniqueAsync(request.Name, null);
            request.Name = request.Name.Trim();
            return await base.InsertAsync(request);
        }

        public override async Task<FuelTypeResponse> UpdateAsync(int id, FuelTypeUpdateRequest request)
        {
            await _updateValidator.ValidateAndThrowAsync(request);
            await EnsureUniqueAsync(request.Name, id);
            request.Name = request.Name.Trim();
            return await base.UpdateAsync(id, request);
        }

        private async Task EnsureUniqueAsync(string name, int? currentId)
        {
            var normalizedName = name.Trim();
            var nameTaken = currentId.HasValue
                ? await _dbContext.FuelTypes.AnyAsync(f => f.Name == normalizedName && f.Id != currentId.Value)
                : await _dbContext.FuelTypes.AnyAsync(f => f.Name == normalizedName);

            if (nameTaken)
            {
                throw new ClinetException($"Fuel type '{normalizedName}' already exists.");
            }
        }
    }
}
