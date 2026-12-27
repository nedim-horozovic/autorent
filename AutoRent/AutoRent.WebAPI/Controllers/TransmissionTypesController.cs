using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;
using AutoRent.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class TransmissionTypesController : BaseCRUDController<TransmissionTypeResponse, TransmissionTypeSearch, TransmissionTypeInsertRequest, TransmissionTypeUpdateRequest, ITransmissionTypeService>
{
    public TransmissionTypesController(ITransmissionTypeService transmissionTypeService) : base(transmissionTypeService)
    {
    }
}
