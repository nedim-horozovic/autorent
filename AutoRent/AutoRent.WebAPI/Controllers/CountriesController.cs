using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;
using AutoRent.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class CountriesController : BaseCRUDController<CountryResponse, CountrySearch, CountryInsertRequest, CountryUpdateRequest, ICountryService>
{
    public CountriesController(ICountryService countryService) : base(countryService)
    {
    }
}
