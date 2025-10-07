using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingApp.Config;
using ParkingApp.Dto;
using ParkingApp.Model;
using ParkingApp.Service.Interfaces;

namespace ParkingApp.Controller;

[ApiController]
[Route("api/occupancy")]
public class OccupancyController : ControllerBase
{
    private readonly IOccupancyService _service;

    public OccupancyController(IOccupancyService service) => _service = service;

    [HttpPost("{lotId}/random")]
    [Authorize(Roles = "admin,desktop,user")]
    [ProducesType(typeof(ParkingSpot))]
    public async Task<IActionResult> OccupyRandom(int lotId, [FromQuery] string plate)
    {
        try
        {
            var username = User.Identity?.Name;
            
            var spot = await _service.RandomOccupySpotAsync(lotId, plate, username!);
            return spot != null ? Ok(spot) : BadRequest("No available spot");
        }
        catch (InvalidOperationException e)
        {
            return Conflict(e.Message);
        }
    }

    [HttpPut("{occupancyId}/complete")]
    [Authorize(Roles = "admin,desktop,user")]
    [ProducesType(typeof(decimal))]
    public async Task<IActionResult> Complete(int occupancyId)
    {
        var username = User.Identity?.Name;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        var cost = await _service.CompleteOccupancyAsync(occupancyId, username!, role!);
        return cost != null ? Ok(cost) : BadRequest("Invalid occupancy");
    }

    [HttpGet("spot/{spotId}")]
    [Authorize(Roles = "admin,desktop")]
    [ProducesType(typeof(List<SpotOccupancy>))]
    public async Task<IActionResult> GetBySpot(int spotId)
    {
        var list = await _service.GetOccupanciesBySpotAsync(spotId);
        return Ok(list);
    }

    [HttpGet("lot/{lotId}")]
    [Authorize(Roles = "admin,desktop")]
    [ProducesType(typeof(List<SpotOccupancy>))]
    public async Task<IActionResult> GetByLot(int lotId)
    {
        var list = await _service.GetOccupanciesByLotAsync(lotId);
        return Ok(list);
    }
    
    [HttpGet]
    [Authorize(Roles = "admin,desktop")]
    [ProducesType(typeof(List<SpotOccupancy>))]
    public async Task<IActionResult> GetAll()
    {
        var list = await _service.GetAll();
        return Ok(list);
    }
}
