using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.WebAPI.Controllers;

[ApiController]
[Authorize]
[Route("[controller]")]
public class RecommendationSignalsController : ControllerBase
{
    private readonly IRecommendationSignalService _signalService;

    public RecommendationSignalsController(IRecommendationSignalService signalService)
    {
        _signalService = signalService;
    }

    [HttpGet]
    public async Task<ActionResult<List<RecommendationSignalResponse>>> GetMine()
    {
        return Ok(await _signalService.GetMineAsync());
    }

    [HttpPost]
    public async Task<ActionResult<RecommendationSignalResponse>> Add([FromBody] RecommendationSignalInsertRequest request)
    {
        try
        {
            return Ok(await _signalService.AddAsync(request));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
