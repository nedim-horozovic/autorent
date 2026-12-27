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
    public class TransmissionTypeService : BaseCRUDService<TransmissionType, TransmissionTypeResponse, TransmissionTypeSearch, TransmissionTypeInsertRequest, TransmissionTypeUpdateRequest>, ITransmissionTypeService
    {
        public TransmissionTypeService(AutoRentDbContext dbContext, IMapper mapper, IValidator<TransmissionTypeInsertRequest> insertValidator, IValidator<TransmissionTypeUpdateRequest> updateValidator)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
        }

        protected override IEnumerable<TransmissionType> ApplyFilters(IEnumerable<TransmissionType> query, TransmissionTypeSearch? search)
        {
            if (search != null)
            {
                if (!string.IsNullOrWhiteSpace(search.Name))
                {
                    query = query.Where(t => t.Name.Contains(search.Name, StringComparison.OrdinalIgnoreCase));
                }

                if (search.IsActive.HasValue)
                {
                    query = query.Where(t => t.IsActive == search.IsActive.Value);
                }
            }

            return query;
        }

        public override async Task<TransmissionTypeResponse> InsertAsync(TransmissionTypeInsertRequest request)
        {
            await _insertValidator.ValidateAndThrowAsync(request);
            await EnsureUniqueAsync(request.Name, null);
            request.Name = request.Name.Trim();
            return await base.InsertAsync(request);
        }

        public override async Task<TransmissionTypeResponse> UpdateAsync(int id, TransmissionTypeUpdateRequest request)
        {
            await _updateValidator.ValidateAndThrowAsync(request);
            await EnsureUniqueAsync(request.Name, id);
            request.Name = request.Name.Trim();
            return await base.UpdateAsync(id, request);
        }

        public override async Task DeleteAsync(int id)
        {
            var entity = await _dbContext.TransmissionTypes.FindAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"Transmission type with id {id} not found.");
            }

            if (await _dbContext.Vehicles.AnyAsync(v => v.TransmissionTypeId == id))
            {
                throw new ClinetException("Transmission type cannot be deleted because it is used by one or more vehicles.");
            }

            _dbContext.TransmissionTypes.Remove(entity);
            await _dbContext.SaveChangesAsync();
        }

        private async Task EnsureUniqueAsync(string name, int? currentId)
        {
            var normalizedName = name.Trim();
            var nameTaken = currentId.HasValue
                ? await _dbContext.TransmissionTypes.AnyAsync(t => t.Name == normalizedName && t.Id != currentId.Value)
                : await _dbContext.TransmissionTypes.AnyAsync(t => t.Name == normalizedName);

            if (nameTaken)
            {
                throw new ClinetException($"Transmission type '{normalizedName}' already exists.");
            }
        }
    }
}
