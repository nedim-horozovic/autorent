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
    public class VehicleCategoryService : BaseCRUDService<VehicleCategory, VehicleCategoryResponse, VehicleCategorySearch, VehicleCategoryInsertRequest, VehicleCategoryUpdateRequest>, IVehicleCategoryService
    {
        public VehicleCategoryService(AutoRentDbContext dbContext, IMapper mapper, IValidator<VehicleCategoryInsertRequest> insertValidator, IValidator<VehicleCategoryUpdateRequest> updateValidator)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
        }

        protected override IEnumerable<VehicleCategory> ApplyFilters(IEnumerable<VehicleCategory> query, VehicleCategorySearch? search)
        {
            if (search != null)
            {
                if (!string.IsNullOrWhiteSpace(search.Name))
                {
                    query = query.Where(c => c.Name.Contains(search.Name, StringComparison.OrdinalIgnoreCase));
                }

                if (search.IsActive.HasValue)
                {
                    query = query.Where(c => c.IsActive == search.IsActive.Value);
                }
            }

            return query;
        }

        public override async Task<VehicleCategoryResponse> InsertAsync(VehicleCategoryInsertRequest request)
        {
            await _insertValidator.ValidateAndThrowAsync(request);
            await EnsureUniqueAsync(request.Name, null);
            request.Name = request.Name.Trim();
            request.Description = request.Description?.Trim() ?? string.Empty;
            return await base.InsertAsync(request);
        }

        public override async Task<VehicleCategoryResponse> UpdateAsync(int id, VehicleCategoryUpdateRequest request)
        {
            await _updateValidator.ValidateAndThrowAsync(request);
            await EnsureUniqueAsync(request.Name, id);
            request.Name = request.Name.Trim();
            request.Description = request.Description?.Trim() ?? string.Empty;
            return await base.UpdateAsync(id, request);
        }

        private async Task EnsureUniqueAsync(string name, int? currentId)
        {
            var normalizedName = name.Trim();
            var nameTaken = currentId.HasValue
                ? await _dbContext.VehicleCategories.AnyAsync(c => c.Name == normalizedName && c.Id != currentId.Value)
                : await _dbContext.VehicleCategories.AnyAsync(c => c.Name == normalizedName);

            if (nameTaken)
            {
                throw new ClinetException($"Category '{normalizedName}' already exists.");
            }
        }
    }
}
