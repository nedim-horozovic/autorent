using AutoRent.Model.Responses;
using AutoRent.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.WebAPI.Controllers;

[ApiController]
[Authorize]
[Route("[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost("reservations/{reservationId}")]
    public async Task<ActionResult<PaymentCreateResponse>> Create(int reservationId)
    {
        try
        {
            return Ok(await _paymentService.CreateAsync(reservationId));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost("orders/{orderId}/confirm")]
    public async Task<ActionResult<PaymentResponse>> Confirm(string orderId)
    {
        try
        {
            return Ok(await _paymentService.ConfirmAsync(orderId));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
