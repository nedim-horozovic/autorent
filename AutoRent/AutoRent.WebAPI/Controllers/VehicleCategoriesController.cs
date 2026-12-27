using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;
using AutoRent.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class VehicleCategoriesController : BaseCRUDController<VehicleCategoryResponse, VehicleCategorySearch, VehicleCategoryInsertRequest, VehicleCategoryUpdateRequest, IVehicleCategoryService>
{
    public VehicleCategoriesController(IVehicleCategoryService vehicleCategoryService) : base(vehicleCategoryService)
    {
    }
}
