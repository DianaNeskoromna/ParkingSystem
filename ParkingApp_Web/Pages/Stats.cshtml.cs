using System.Text.Json;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ParkingApp_Web.Dto;
using ParkingApp_Web.Service;

namespace ParkingApp_Web.Pages;

public class StatsModel : PageModel
{
    private readonly ApiService _api;
    public List<OccupancyDto> Occupancies { get; set; } = new();
    public List<HistoryDto> History { get; set; } = new();

    public StatsModel(ApiService api)
    {
        _api = api;
    }

    public async Task OnGetAsync()
    {
        Occupancies = await _api.GetAllOccupanciesAsync();
        History = await _api.GetAllHistoryAsync();

        var revenueByHour = Enumerable.Range(0, 24).ToDictionary(h => h, h => 0m);
        foreach (var o in Occupancies)
        {
            if (o.Cost.HasValue)
            {
                var hour = o.StartTime.Hour;
                revenueByHour[hour] += o.Cost.Value;
            }
        }

        var occupiedByHour = Enumerable.Range(0, 24).ToDictionary(h => h, h => 0);
        var maintenanceByHour = Enumerable.Range(0, 24).ToDictionary(h => h, h => 0);

        foreach (var h in History)
        {
            var hour = h.ChangeDate.Hour;
            if (h.NewStatus == 1) occupiedByHour[hour]++;
            if (h.NewStatus == 2) maintenanceByHour[hour]++;
        }

        ViewData["RevenueByHour"] = JsonSerializer.Serialize(revenueByHour);
        ViewData["OccupiedByHour"] = JsonSerializer.Serialize(occupiedByHour);
        ViewData["MaintenanceByHour"] = JsonSerializer.Serialize(maintenanceByHour);
    }
}
