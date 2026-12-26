using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;
using AutoRent.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.WebAPI.Controllers;

[Authorize]
public class ProductReviewsController
    : BaseCRUDController<ProductReviewResponse, ProductReviewSearchObject, ProductReviewInsertRequest, ProductReviewUpdateRequest, IProductReviewService>
{
    public ProductReviewsController(IProductReviewService productReviewService)
        : base(productReviewService)
    {
    }
}
