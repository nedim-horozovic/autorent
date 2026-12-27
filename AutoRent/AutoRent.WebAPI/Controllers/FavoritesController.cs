using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.WebAPI.Controllers;

[ApiController]
[Authorize]
[Route("[controller]")]
public class FavoritesController : ControllerBase
{
    private readonly IFavoriteService _favoriteService;

    public FavoritesController(IFavoriteService favoriteService)
    {
        _favoriteService = favoriteService;
    }

    [HttpGet]
    public async Task<ActionResult<List<VehicleResponse>>> GetMine()
    {
        return Ok(await _favoriteService.GetMineAsync());
    }

    [HttpGet("{vehicleId}")]
    public async Task<ActionResult<FavoriteStatusResponse>> GetStatus(int vehicleId)
    {
        try
        {
            return Ok(await _favoriteService.GetStatusAsync(vehicleId));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<ActionResult<FavoriteStatusResponse>> Add([FromBody] FavoriteInsertRequest request)
    {
        try
        {
            return Ok(await _favoriteService.AddAsync(request.VehicleId));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{vehicleId}")]
    public async Task<IActionResult> Remove(int vehicleId)
    {
        try
        {
            await _favoriteService.RemoveAsync(vehicleId);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
