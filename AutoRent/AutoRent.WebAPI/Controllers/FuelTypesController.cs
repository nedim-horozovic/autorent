using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;
using AutoRent.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class FuelTypesController : BaseCRUDController<FuelTypeResponse, FuelTypeSearch, FuelTypeInsertRequest, FuelTypeUpdateRequest, IFuelTypeService>
{
    public FuelTypesController(IFuelTypeService fuelTypeService) : base(fuelTypeService)
    {
    }
}
