using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;

namespace AutoRent.Services
{
    public interface ICountryService : IBaseCRUDService<CountryResponse, CountrySearch, CountryInsertRequest, CountryUpdateRequest>
    {
    }
}
