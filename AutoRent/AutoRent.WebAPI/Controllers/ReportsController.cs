using AutoRent.Model.Responses;
using AutoRent.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.WebAPI.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("revenue")]
    public async Task<ActionResult<RevenueReportResponse>> GetRevenue([FromQuery] int year, [FromQuery] int month)
    {
        return Ok(await _reportService.GetRevenueAsync(year, month));
    }

    [HttpGet("top-vehicles")]
    public async Task<ActionResult<TopVehicleReportResponse>> GetTopVehicles([FromQuery] int year, [FromQuery] int month)
    {
        return Ok(await _reportService.GetTopVehiclesAsync(year, month));
    }

    [HttpGet("revenue/pdf")]
    public async Task<IActionResult> GetRevenuePdf([FromQuery] int year, [FromQuery] int month)
    {
        var pdf = await _reportService.GetRevenuePdfAsync(year, month);
        return File(pdf, "application/pdf", $"revenue-{year}-{month:00}.pdf");
    }

    [HttpGet("top-vehicles/pdf")]
    public async Task<IActionResult> GetTopVehiclesPdf([FromQuery] int year, [FromQuery] int month)
    {
        var pdf = await _reportService.GetTopVehiclesPdfAsync(year, month);
        return File(pdf, "application/pdf", $"top-vehicles-{year}-{month:00}.pdf");
    }
}
