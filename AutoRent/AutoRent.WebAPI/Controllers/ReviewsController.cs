using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;
using AutoRent.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.WebAPI.Controllers;

[ApiController]
[Authorize]
[Route("[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewsController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<PageResult<ReviewResponse>> GetAll([FromQuery] ReviewSearch? filter)
    {
        return await _reviewService.GetAllAsync(filter);
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<ReviewResponse>>> GetMine()
    {
        return Ok(await _reviewService.GetMineAsync());
    }

    [HttpGet("eligible")]
    public async Task<ActionResult<List<ReviewEligibleResponse>>> GetEligible()
    {
        return Ok(await _reviewService.GetEligibleAsync());
    }

    [HttpPost]
    public async Task<ActionResult<ReviewResponse>> Create([FromBody] ReviewInsertRequest request)
    {
        try
        {
            return Ok(await _reviewService.CreateAsync(request));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
