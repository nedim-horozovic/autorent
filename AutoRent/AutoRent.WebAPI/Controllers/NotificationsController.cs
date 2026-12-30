using AutoRent.Model.Responses;
using AutoRent.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.WebAPI.Controllers;

[ApiController]
[Authorize]
[Route("[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<NotificationResponse>>> GetMine()
    {
        return Ok(await _notificationService.GetMineAsync());
    }

    [HttpPost("{id}/read")]
    public async Task<ActionResult<NotificationResponse>> MarkRead(int id)
    {
        try
        {
            return Ok(await _notificationService.MarkReadAsync(id));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
