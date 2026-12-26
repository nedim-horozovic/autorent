using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AutoRent.Services
{
    public interface IBaseReadService<TResponse, TSearch>
        where TSearch : BaseSearchObject
    {
        Task<TResponse> GetByIdAsync(int id);
        Task<PageResult<TResponse>> GetAllAsync(TSearch? search = null);
    }
}
