using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;
using AutoRent.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.WebAPI.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("[controller]")]
public class ServiceRecordsController : ControllerBase
{
    private readonly IServiceRecordService _serviceRecordService;

    public ServiceRecordsController(IServiceRecordService serviceRecordService)
    {
        _serviceRecordService = serviceRecordService;
    }

    [HttpGet]
    public async Task<PageResult<ServiceRecordResponse>> GetAll([FromQuery] ServiceRecordSearch? filter)
    {
        return await _serviceRecordService.GetAllAsync(filter);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ServiceRecordResponse>> GetById(int id)
    {
        try
        {
            return Ok(await _serviceRecordService.GetByIdAsync(id));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<ActionResult<ServiceRecordResponse>> Create([FromBody] ServiceRecordInsertRequest request)
    {
        try
        {
            return Ok(await _serviceRecordService.CreateAsync(request));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost("{id}/complete")]
    public async Task<ActionResult<ServiceRecordResponse>> Complete(int id)
    {
        try
        {
            return Ok(await _serviceRecordService.CompleteAsync(id));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
