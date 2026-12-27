using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;
using AutoRent.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class CitiesController : BaseCRUDController<CityResponse, CitySearch, CityInsertRequest, CityUpdateRequest, ICityService>
{
    public CitiesController(ICityService cityService) : base(cityService)
    {
    }
}
