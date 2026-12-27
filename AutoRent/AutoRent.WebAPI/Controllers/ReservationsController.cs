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
public class ReservationsController : ControllerBase
{
    private readonly IReservationService _reservationService;

    public ReservationsController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<PageResult<ReservationResponse>> GetAll([FromQuery] ReservationSearch? filter)
    {
        return await _reservationService.GetAllAsync(filter);
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<ReservationResponse>>> GetMine()
    {
        return Ok(await _reservationService.GetMineAsync());
    }

    [HttpGet("quote")]
    public async Task<ActionResult<ReservationQuoteResponse>> GetQuote(
        [FromQuery] int vehicleId,
        [FromQuery] DateTime startAt,
        [FromQuery] DateTime endAt)
    {
        try
        {
            return Ok(await _reservationService.GetQuoteAsync(vehicleId, startAt, endAt));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<ActionResult<ReservationResponse>> Create([FromBody] ReservationInsertRequest request)
    {
        try
        {
            return Ok(await _reservationService.CreateAsync(request));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ReservationResponse>> GetById(int id)
    {
        try
        {
            return Ok(await _reservationService.GetByIdAsync(id));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/confirm")]
    public async Task<ActionResult<ReservationResponse>> Confirm(int id)
    {
        try
        {
            return Ok(await _reservationService.ConfirmAsync(id));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/reject")]
    public async Task<ActionResult<ReservationResponse>> Reject(int id, [FromBody] ReservationRejectRequest request)
    {
        try
        {
            return Ok(await _reservationService.RejectAsync(id, request));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost("{id}/cancel")]
    public async Task<ActionResult<ReservationResponse>> Cancel(int id, [FromBody] ReservationCancelRequest? request)
    {
        try
        {
            return Ok(await _reservationService.CancelAsync(id, request ?? new ReservationCancelRequest()));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/pickup")]
    public async Task<ActionResult<ReservationResponse>> PickUp(int id)
    {
        try
        {
            return Ok(await _reservationService.PickUpAsync(id));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/complete")]
    public async Task<ActionResult<ReservationResponse>> Complete(int id)
    {
        try
        {
            return Ok(await _reservationService.CompleteAsync(id));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
