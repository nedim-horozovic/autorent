using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;
using AutoRent.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class PickupLocationsController : BaseCRUDController<PickupLocationResponse, PickupLocationSearch, PickupLocationInsertRequest, PickupLocationUpdateRequest, IPickupLocationService>
{
    public PickupLocationsController(IPickupLocationService pickupLocationService) : base(pickupLocationService)
    {
    }
}
