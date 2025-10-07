using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingApp.Config;
using ParkingApp.Dto;
using ParkingApp.Model;
using ParkingApp.Service.Interfaces;

namespace ParkingApp.Controller;

[ApiController]
[Route("api/parking-lots")]
public class ParkingLotController : ControllerBase
{
    private readonly IParkingLotService _service;

    public ParkingLotController(IParkingLotService service) => _service = service;

    [HttpGet]
    [Authorize(Roles = "admin,desktop,user")]
    [ProducesType(typeof(List<ParkingLot>))]
    public async Task<IActionResult> GetAll()
    {
        var list = await _service.GetAllAsync();
        return Ok(list);
    }
    
    [HttpGet("{id}")]
    [Authorize(Roles = "admin,desktop,user")]
    [ProducesType(typeof(ParkingLot))]
    public async Task<IActionResult> GetById(int id)
    {
        var lot = await _service.GetByIdAsync(id);
        if (lot == null) return NotFound();
        return Ok(lot);
    }

    [HttpPost]
    [Authorize(Roles = "admin,desktop")]
    [ProducesType(typeof(ParkingLot))]
    public async Task<IActionResult> Create([FromBody] CreateParkingLotDto dto)
    {
        var lot = await _service.CreateParkingLotAsync(dto.Name, dto.Latitude, dto.Longitude, dto.HourlyRate);
        return Ok(lot);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "admin,desktop")]
    [ProducesType(typeof(ParkingLot))]
    public async Task<IActionResult> Update(int id, [FromBody] CreateParkingLotDto dto)
    {
        var lot = await _service.UpdateParkingLotAsync(id, dto.Name, dto.Latitude, dto.Longitude, dto.HourlyRate);
        if (lot == null) return NotFound();
        return Ok(lot);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    [ProducesType(typeof(void))]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteParkingLotAsync(id);
        return NoContent();
    }
}