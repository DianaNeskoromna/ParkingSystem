using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingApp.Config;
using ParkingApp.Dto;
using ParkingApp.Model;
using ParkingApp.Service.Interfaces;

namespace ParkingApp.Controller;

[ApiController]
[Route("api/history")]
[Authorize(Roles = "admin,desktop")]
public class HistoryController : ControllerBase
{
    private readonly IHistoryService _service;

    public HistoryController(IHistoryService service) => _service = service;
    
    [HttpGet]
    [ProducesType(typeof(List<SpotStatusHistory>))]
    public async Task<IActionResult> GetAll(int spotId)
    {
        var list = await _service.GetAll();
        return Ok(list);
    }

    [HttpGet("spot/{spotId}")]
    [ProducesType(typeof(List<SpotStatusHistory>))]
    public async Task<IActionResult> GetBySpot(int spotId)
    {
        var list = await _service.GetHistoryBySpotAsync(spotId);
        return Ok(list);
    }

    [HttpGet("lot/{lotId}")]
    [ProducesType(typeof(List<SpotStatusHistory>))]
    public async Task<IActionResult> GetByLot(int lotId)
    {
        var list = await _service.GetHistoryByLotAsync(lotId);
        return Ok(list);
    }
}