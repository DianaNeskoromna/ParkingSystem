using System.Net;
using System.Net.Http.Headers;
using ParkingAppMaui.Dto;

namespace ParkingAppMaui.Services;

using System.Net.Http.Json;

public class ApiService
{
    private readonly HttpClient _http;

    public ApiService(HttpClient httpClient)
    {
        _http = httpClient;
    }

    // ParkingLots
    public async Task<List<ParkingLotDto>> GetParkingLotsAsync()
    {
        return await _http.GetFromJsonAsync<List<ParkingLotDto>>("parking-lots") ?? new();
    }

    public async Task<ParkingLotDto?> GetParkingLotByIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<ParkingLotDto>($"parking-lots/{id}");
    }

    public async Task<ParkingLotDto?> CreateParkingLotAsync(CreateParkingLotDto dto)
    {
        var response = await _http.PostAsJsonAsync("parking-lots", dto);
        return await response.Content.ReadFromJsonAsync<ParkingLotDto>();
    }

    public async Task<ParkingLotDto?> UpdateParkingLotAsync(int id, CreateParkingLotDto dto)
    {
        var response = await _http.PutAsJsonAsync($"parking-lots/{id}", dto);
        return await response.Content.ReadFromJsonAsync<ParkingLotDto>();
    }

    public async Task DeleteParkingLotAsync(int id)
    {
        await _http.DeleteAsync($"parking-lots/{id}");
    }

    // Spots
    public async Task<List<ParkingSpotDto>> GetSpotsByLotIdAsync(int lotId)
    {
        return await _http.GetFromJsonAsync<List<ParkingSpotDto>>($"spots/{lotId}") ?? new();
    }

    public async Task<ParkingSpotDto?> CreateSpotAsync(int lotId)
    {
        var response = await _http.PostAsync($"spots/{lotId}", null);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ParkingSpotDto>();
    }

    public async Task<bool> MarkSpotMaintenanceAsync(int spotId)
    {
        var response = await _http.PutAsync($"spots/{spotId}/maintenance", null);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> ReleaseFromMaintenanceAsync(int spotId)
    {
        var response = await _http.PutAsync($"spots/{spotId}/release", null);
        return response.IsSuccessStatusCode;
    }

    public async Task DeleteSpotAsync(int spotId)
    {
        await _http.DeleteAsync($"spots/{spotId}");
    }

    // Occupancy
    public async Task<ParkingSpotDto?> OccupyRandomAsync(int lotId, string plate)
    {
        var response = await _http.PostAsync($"occupancy/{lotId}/random?plate={plate}", null);
        if (response.StatusCode == HttpStatusCode.Conflict) 
            throw new InvalidOperationException("Spot already occupied");
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<ParkingSpotDto>();
    }

    public async Task<decimal?> CompleteOccupancyAsync(int spotId)
    {
        var response = await _http.PutAsync($"occupancy/{spotId}/complete", null);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<decimal>();
    }

    public async Task<List<OccupancyDto>> GetOccupancyBySpotAsync(int spotId)
    {
        return await _http.GetFromJsonAsync<List<OccupancyDto>>($"occupancy/spot/{spotId}") ?? new();
    }

    public async Task<List<OccupancyDto>> GetOccupancyByLotAsync(int lotId)
    {
        return await _http.GetFromJsonAsync<List<OccupancyDto>>($"occupancy/lot/{lotId}") ?? new();
    }

    // History
    public async Task<List<HistoryDto>> GetHistoryBySpotAsync(int spotId)
    {
        return await _http.GetFromJsonAsync<List<HistoryDto>>($"history/spot/{spotId}") ?? new();
    }

    public async Task<List<HistoryDto>> GetHistoryByLotAsync(int lotId)
    {
        return await _http.GetFromJsonAsync<List<HistoryDto>>($"history/lot/{lotId}") ?? new();
    }
}