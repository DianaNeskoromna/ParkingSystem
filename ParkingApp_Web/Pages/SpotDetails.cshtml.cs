using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ParkingApp_Web.Dto;
using ParkingApp_Web.Service;

namespace ParkingApp_Web.Pages;

public class SpotDetailsModel : PageModel
{
    private readonly ApiService _api;

    public SpotDetailsModel(ApiService api)
    {
        _api = api;
    }

    [BindProperty(SupportsGet = true)]
    public int LotId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int SpotId { get; set; }

    public ParkingSpotDto Spot { get; set; }
    public List<OccupancyDto> Occupancies { get; set; } = new();
    public List<HistoryDto> History { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        var spots = await _api.GetSpotsByLotIdAsync(LotId);
        Spot = spots.FirstOrDefault(s => s.Id == SpotId);

        if (Spot == null)
            return NotFound();
        
        Occupancies = await _api.GetOccupanciesBySpotAsync(SpotId);
        History = await _api.GetHistoryBySpotAsync(SpotId);

        ViewData["HistoryPoints"] = JsonSerializer.Serialize(History
            .OrderBy(h => h.ChangeDate)
            .Select(h => new {
                ChangeDate = h.ChangeDate.ToLocalTime(), 
                NewStatus = h.NewStatus
            }));

        return Page();
    }
}
