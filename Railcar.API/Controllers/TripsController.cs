using Microsoft.AspNetCore.Mvc;
using RailCar.Core.Interfaces;
using RailCar.Core.Models.DTOs;

namespace RailCar.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TripsController : ControllerBase
{
    private readonly ITripService _tripService;
    private readonly ILogger<TripsController> _logger;

    public TripsController(ITripService tripService, ILogger<TripsController> logger)
    {
        _tripService = tripService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<TripDto>>> GetAllTrips()
    {
        var trips = await _tripService.GetAllTripsAsync();
        return Ok(trips);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TripDto>> GetTrip(int id)
    {
        var trip = await _tripService.GetTripByIdAsync(id);
        
        if (trip == null)
            return NotFound();

        return Ok(trip);
    }

    [HttpPost("upload")]
    public async Task<ActionResult<UploadResultDto>> UploadEvents(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new UploadResultDto { Success = false, Message = "No file uploaded or file is empty" });
        }
        
        // Validate file size (max 10MB)
        const long maxFileSize = 10 * 1024 * 1024;
        if (file.Length > maxFileSize)
        {
            return BadRequest(new UploadResultDto { Success = false, Message = $"File size exceeds maximum of {maxFileSize / 1024 / 1024}MB" });
        }
        
        // Validate file type
        var allowedExtensions = new[] { ".xlsx", ".xls" };
        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(fileExtension))
        {
            return BadRequest(new UploadResultDto { Success = false, Message = "Only Excel files (.xlsx, .xls) are allowed" });
        }

        using var stream = file.OpenReadStream();
        var result = await _tripService.ProcessEventsFileAsync(stream, file.FileName);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}
