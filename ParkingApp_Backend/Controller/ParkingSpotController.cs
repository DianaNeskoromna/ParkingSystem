using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingApp.Config;
using ParkingApp.Dto;
using ParkingApp.Model;
using ParkingApp.Service.Interfaces;

namespace ParkingApp.Controller;

[ApiController]
[Route("api/spots")]
public class ParkingSpotController : ControllerBase
{
    private readonly IParkingSpotService _service;

    public ParkingSpotController(IParkingSpotService service) => _service = service;

    [HttpPost("{lotId}")]
    [Authorize(Roles = "admin,desktop")]
    [ProducesType(typeof(ParkingSpot))]
    public async Task<IActionResult> Create(int lotId)
    {
        var id = await _service.CreateParkingSpotAsync(lotId);
        return Ok(id);
    }

    [HttpPut("{spotId}/maintenance")]
    [Authorize(Roles = "admin,desktop")]
    [ProducesType(typeof(bool))]
    public async Task<IActionResult> ToMaintenance(int spotId)
    {
        var success = await _service.MarkSpotMaintenanceAsync(spotId);
        return success ? Ok() : BadRequest();
    }

    [HttpPut("{spotId}/release")]
    [Authorize(Roles = "admin,desktop")]
    [ProducesType(typeof(bool))]
    public async Task<IActionResult> ReleaseFromMaintenance(int spotId)
    {
        var success = await _service.ReleaseFromMaintenanceAsync(spotId);
        return success ? Ok() : BadRequest();
    }

    [HttpGet("{lotId}")]
    [Authorize(Roles = "admin,desktop,user")]
    [ProducesType(typeof(List<ParkingSpot>))]
    public async Task<IActionResult> GetByLot(int lotId)
    {
        var spots = await _service.GetAllByLotIdAsync(lotId);
        return Ok(spots);
    }

    [HttpDelete("{spotId}")]
    [Authorize(Roles = "admin")]
    [ProducesType(typeof(void))]
    public async Task<IActionResult> Delete(int spotId)
    {
        await _service.DeleteParkingSpotAsync(spotId);
        return NoContent();
    }
}