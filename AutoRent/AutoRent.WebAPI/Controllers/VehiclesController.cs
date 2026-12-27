using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;
using AutoRent.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class VehiclesController : BaseCRUDController<VehicleResponse, VehicleSearch, VehicleInsertRequest, VehicleUpdateRequest, IVehicleService>
{
    private readonly IVehicleService _vehicleService;

    public VehiclesController(IVehicleService vehicleService) : base(vehicleService)
    {
        _vehicleService = vehicleService;
    }

    [HttpGet]
    public override async Task<PageResult<VehicleResponse>> GetAll([FromQuery] VehicleSearch? filter)
    {
        return await _service.GetAllAsync(filter);
    }

    [HttpGet("{id}/images")]
    public async Task<ActionResult<List<VehicleImageResponse>>> GetImages(int id)
    {
        try
        {
            var images = await _vehicleService.GetImagesAsync(id);
            return Ok(images);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpGet("{id}/images/{imageId}")]
    public async Task<ActionResult<VehicleImageContentResponse>> GetImage(int id, int imageId)
    {
        try
        {
            var image = await _vehicleService.GetImageContentAsync(id, imageId);
            return Ok(image);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/images")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<VehicleImageResponse>> UploadImage(int id, IFormFile file, [FromForm] bool isPrimary = false)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "Image file is required." });
            }

            await using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            var created = await _vehicleService.UploadImageAsync(id, file.FileName, file.ContentType, stream.ToArray(), isPrimary);
            return Ok(created);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}/images/{imageId}/primary")]
    public async Task<IActionResult> SetPrimaryImage(int id, int imageId)
    {
        try
        {
            await _vehicleService.SetPrimaryImageAsync(id, imageId);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}/images/{imageId}")]
    public async Task<IActionResult> DeleteImage(int id, int imageId)
    {
        try
        {
            await _vehicleService.DeleteImageAsync(id, imageId);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
