using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;

namespace AutoRent.Services
{
    public interface ICityService : IBaseCRUDService<CityResponse, CitySearch, CityInsertRequest, CityUpdateRequest>
    {
    }
}
