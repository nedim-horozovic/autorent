using AutoRent.Services;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;
using Microsoft.AspNetCore.Mvc;
using AutoRent.Model.Requests;

namespace AutoRent.WebAPI.Controllers;

public class UnitOfMeasuresController : BaseCRUDController<UnitOfMeasureResponse, UnitOfMeasureSearch, UnitOfMeasureInsertRequest, UnitOfMeasureUpdateRequest, IUnitOfMeasureService>
{
    public UnitOfMeasuresController(IUnitOfMeasureService unitOfMeasureService) : base(unitOfMeasureService)
    {
    }
}
