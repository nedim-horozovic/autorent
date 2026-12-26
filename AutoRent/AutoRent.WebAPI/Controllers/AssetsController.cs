using AutoRent.Services;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;
using Microsoft.AspNetCore.Mvc;
using AutoRent.Model.Requests;

namespace AutoRent.WebAPI.Controllers;

public class AssetsController : BaseCRUDController<AssetResponse, AssetSearch, AssetInsertRequest, AssetUpdateRequest, IAssetService>
{
    public AssetsController(IAssetService assetService) : base(assetService)
    {
    }
}
