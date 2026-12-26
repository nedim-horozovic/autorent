using AutoRent.Services;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;
using Microsoft.AspNetCore.Mvc;
using AutoRent.Model.Requests;

namespace AutoRent.WebAPI.Controllers;

public class ProductTypesController : BaseCRUDController<ProductTypeResponse, ProductTypeSearch, ProductTypeInsertRequest, ProductTypeUpdateRequest, IProductTypeService>
{
    public ProductTypesController(IProductTypeService productTypeService) : base(productTypeService)
    {
    }
}
