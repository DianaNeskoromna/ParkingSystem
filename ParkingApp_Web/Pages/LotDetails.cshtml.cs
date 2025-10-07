using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ParkingApp_Web.Dto;
using ParkingApp_Web.Service;

namespace ParkingApp_Web.Pages;

public class LotDetailsModel : PageModel
{
    private readonly ApiService _api;

    public LotDetailsModel(ApiService api)
    {
        _api = api;
    }

    public ParkingLotDto? Lot { get; set; }
    public List<ParkingSpotDto> Spots { get; set; } = new();
    public List<OccupancyDto> Occupancies { get; set; } = new();
    public List<HistoryDto> History { get; set; } = new();
    public string ActiveTab { get; set; } = "Spots";

    public async Task<IActionResult> OnGetAsync(int id, string tab = "Spots")
    {
        Lot = await _api.GetParkingLotAsync(id);
        if (Lot == null) return NotFound();


        if (User.IsInRole("admin"))
        {
            Occupancies = await _api.GetOccupanciesByLotAsync(id);

            History = await _api.GetHistoryByLotAsync(id);
        }

        Spots = await _api.GetSpotsByLotIdAsync(id);
        
        var revenueByPeriod = new Dictionary<string, decimal>
        {
            ["Night (00-06)"] = 0,
            ["Morning (06-12)"] = 0,
            ["Afternoon (12-18)"] = 0,
            ["Evening (18-24)"] = 0
        };

        foreach (var occ in Occupancies)
        {
            if (occ.StartTime != default && occ.Cost.HasValue)
            {
                var hour = occ.StartTime.Hour;
                var value = occ.Cost.Value;

                if (hour < 6) revenueByPeriod["Night (00-06)"] += value;
                else if (hour < 12) revenueByPeriod["Morning (06-12)"] += value;
                else if (hour < 18) revenueByPeriod["Afternoon (12-18)"] += value;
                else revenueByPeriod["Evening (18-24)"] += value;
            }
        }

        ViewData["RevenueByPeriod"] = JsonSerializer.Serialize(revenueByPeriod);
        
        int[] occupiedHours = new int[24];
        int[] maintenanceHours = new int[24];

        foreach (var occ in Occupancies)
        {
            if (occ.StartTime != default)
                occupiedHours[occ.StartTime.Hour]++;
        }

        foreach (var h in History.Where(h => h.NewStatus == 2)) // Maintenance = 2
        {
            maintenanceHours[h.ChangeDate.Hour]++;
        }

        ViewData["OccupiedByHour"] = JsonSerializer.Serialize(occupiedHours);
        ViewData["MaintenanceByHour"] = JsonSerializer.Serialize(maintenanceHours);

        return Page();
    }

    public async Task<IActionResult> OnPostAssignRandomAsync(int id, string plate)
    {
        ParkingSpotDto? result = null;

        try
        {
            result = await _api.OccupyRandomAsync(id, plate);

            if (result == null)
            {
                ModelState.AddModelError("", "Assignment failed.");
                TempData["AssignError"] = "Assignment failed. No spot available.";
            }
            else
            {
                TempData["AssignedSpotNumber"] = result.SpotNumber;
            }
        }
        catch (InvalidOperationException)
        {
            TempData["AssignError"] = $"Plate {plate} is already occupying a spot.";
        }

        return RedirectToPage(new { id, tab = "Spots" });
    }

    public async Task<IActionResult> OnPostCreateSpotAsync(int id)
    {
        var result = await _api.CreateSpotAsync(id);
        if (result == null)
        {
            TempData["CreatedSpotError"] = "Spot creation failed. ";
        }
        else
        {
            TempData["CreatedSpotNumber"] = result.SpotNumber;
        }

        return RedirectToPage(new { id, tab = "Spots" });
    }

    public async Task<IActionResult> OnPostSetMaintenanceAsync(int id, int spotId)
    {
        await _api.MarkSpotMaintenanceAsync(spotId);
        return RedirectToPage(new { id, tab = "Spots" });
    }

    public async Task<IActionResult> OnPostReleaseSpotAsync(int id, int spotId)
    {
        await _api.ReleaseFromMaintenanceAsync(spotId);
        return RedirectToPage(new { id, tab = "Spots" });
    }

    public async Task<IActionResult> OnPostCompleteOccupancyAsync(int id, int spotId)
    {
        await _api.CompleteOccupancyAsync(spotId);
        return RedirectToPage(new { id, tab = "Spots" });
    }

    public async Task<IActionResult> OnPostDeleteSpotAsync(int lotId, int spotId, string spotNumber)
    {
        var result = await _api.DeleteSpotAsync(spotId);
        if (result != null)
        {
            TempData["DeletedSpotNumber"] = spotNumber;
        }
        else
        {
            TempData["DeleteSpotError"] = "Failed to delete spot.";
        }

        return RedirectToPage(new { lotId, tab = "Spots" });
    }
}