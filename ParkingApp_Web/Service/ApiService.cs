using System.Net;
using ParkingApp_Web.Dto;
using ParkingApp.Model;

namespace ParkingApp_Web.Service;

public class ApiService
{
    private readonly HttpClient _client;

    public ApiService(HttpClient httpClient)
    {
        _client = httpClient;
    }

    // ===== PARKING LOTS =====
    public async Task<List<ParkingLotDto>> GetParkingLotsAsync() =>
        await _client.GetFromJsonAsync<List<ParkingLotDto>>("parking-lots") ?? new();

    public async Task<ParkingLotDto?> GetParkingLotAsync(int id) =>
        await _client.GetFromJsonAsync<ParkingLotDto>($"parking-lots/{id}");

    public async Task<ParkingLotDto?> CreateParkingLotAsync(CreateParkingLotDto dto)
    {
        var response = await _client.PostAsJsonAsync("parking-lots", dto);
        return await response.Content.ReadFromJsonAsync<ParkingLotDto>();
    }

    public async Task<ParkingLotDto?> UpdateParkingLotAsync(int id, CreateParkingLotDto dto)
    {
        var response = await _client.PutAsJsonAsync($"parking-lots/{id}", dto);
        return await response.Content.ReadFromJsonAsync<ParkingLotDto>();
    }

    public async Task DeleteParkingLotAsync(int id) =>
        await _client.DeleteAsync($"parking-lots/{id}");

    // ===== SPOTS =====
    public async Task<List<ParkingSpotDto>> GetSpotsByLotIdAsync(int lotId) =>
        await _client.GetFromJsonAsync<List<ParkingSpotDto>>($"spots/{lotId}") ?? new();

    public async Task<ParkingSpotDto?> CreateSpotAsync(int lotId)
    {
        var response = await _client.PostAsync($"spots/{lotId}", null);
        return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<ParkingSpotDto>() : null;
    }

    public async Task MarkSpotMaintenanceAsync(int spotId) =>
        await _client.PutAsync($"spots/{spotId}/maintenance", null);

    public async Task ReleaseFromMaintenanceAsync(int spotId) =>
        await _client.PutAsync($"spots/{spotId}/release", null);

    public async Task<int?> DeleteSpotAsync(int spotId)
    {
        var response = await _client.DeleteAsync($"spots/{spotId}");
        return response.IsSuccessStatusCode ? spotId : null;
    }

    // ===== OCCUPANCY =====
    public async Task<ParkingSpotDto?> OccupyRandomAsync(int lotId, string plate)
    {
        var response = await _client.PostAsync($"occupancy/{lotId}/random?plate={plate}", null);
        if (response.StatusCode == HttpStatusCode.Conflict) 
            throw new InvalidOperationException("Spot already occupied");
        return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<ParkingSpotDto>() : null;
    }

    public async Task<decimal?> CompleteOccupancyAsync(int occupancyId)
    {
        var response = await _client.PutAsync($"occupancy/{occupancyId}/complete", null);
        return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<decimal>() : null;
    }

    public async Task<List<OccupancyDto>> GetOccupanciesByLotAsync(int lotId) =>
        await _client.GetFromJsonAsync<List<OccupancyDto>>($"occupancy/lot/{lotId}") ?? new();
    
    public async Task<List<OccupancyDto>> GetAllOccupanciesAsync() =>
        await _client.GetFromJsonAsync<List<OccupancyDto>>($"occupancy") ?? new();

    public async Task<List<OccupancyDto>> GetOccupanciesBySpotAsync(int spotId) =>
        await _client.GetFromJsonAsync<List<OccupancyDto>>($"occupancy/spot/{spotId}") ?? new();

    // ===== HISTORY =====
    public async Task<List<HistoryDto>> GetHistoryBySpotAsync(int spotId) =>
        await _client.GetFromJsonAsync<List<HistoryDto>>($"history/spot/{spotId}") ?? new();   
    
    public async Task<List<HistoryDto>> GetAllHistoryAsync() =>
        await _client.GetFromJsonAsync<List<HistoryDto>>($"history") ?? new();

    public async Task<List<HistoryDto>> GetHistoryByLotAsync(int lotId) =>
        await _client.GetFromJsonAsync<List<HistoryDto>>($"history/lot/{lotId}") ?? new();
}
