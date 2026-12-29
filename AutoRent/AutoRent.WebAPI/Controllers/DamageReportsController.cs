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
public class DamageReportsController : ControllerBase
{
    private readonly IDamageReportService _damageReportService;

    public DamageReportsController(IDamageReportService damageReportService)
    {
        _damageReportService = damageReportService;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<PageResult<DamageReportResponse>> GetAll([FromQuery] DamageReportSearch? filter)
    {
        return await _damageReportService.GetAllAsync(filter);
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<DamageReportResponse>>> GetMine()
    {
        return Ok(await _damageReportService.GetMineAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DamageReportResponse>> GetById(int id)
    {
        try
        {
            return Ok(await _damageReportService.GetByIdAsync(id));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<ActionResult<DamageReportResponse>> Create([FromBody] DamageReportInsertRequest request)
    {
        try
        {
            return Ok(await _damageReportService.CreateAsync(request));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpGet("{id}/photos")]
    public async Task<ActionResult<List<DamageReportPhotoResponse>>> GetPhotos(int id)
    {
        try
        {
            return Ok(await _damageReportService.GetPhotosAsync(id));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpGet("{id}/photos/{photoId}")]
    public async Task<ActionResult<DamageReportPhotoContentResponse>> GetPhoto(int id, int photoId)
    {
        try
        {
            return Ok(await _damageReportService.GetPhotoContentAsync(id, photoId));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost("{id}/photos")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<DamageReportPhotoResponse>> UploadPhoto(int id, IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "Image file is required." });
            }

            await using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            var created = await _damageReportService.UploadPhotoAsync(id, file.FileName, file.ContentType, stream.ToArray());
            return Ok(created);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/start")]
    public async Task<ActionResult<DamageReportResponse>> Start(int id)
    {
        try
        {
            return Ok(await _damageReportService.StartAsync(id));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/assign")]
    public async Task<ActionResult<DamageReportResponse>> Assign(int id, [FromBody] DamageReportAssignRequest? request)
    {
        try
        {
            return Ok(await _damageReportService.AssignAsync(id, request ?? new DamageReportAssignRequest()));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/resolve")]
    public async Task<ActionResult<DamageReportResponse>> Resolve(int id)
    {
        try
        {
            return Ok(await _damageReportService.ResolveAsync(id));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
