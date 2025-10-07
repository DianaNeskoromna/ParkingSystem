using System.Net;
using ParkingApp_Web.Dto;
using ParkingApp.Model;

namespace ParkingApp_Web.Service;

public class AuthApiService
{
    private readonly HttpClient _client;

    public AuthApiService(IHttpClientFactory httpClientFactory)
    {
        _client = httpClientFactory.CreateClient("ApiClient");
    }

    // ===== AUTH =====
    public async Task<LoginResultDto?> LoginAsync(LoginDto dto)
    {
        var response = await _client.PostAsJsonAsync("auth/login", dto);
        return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<LoginResultDto>() : null;
    }

    public async Task<string?> RegisterAsync(RegisterDto dto)
    {
        var response = await _client.PostAsJsonAsync("auth/register", dto);
        return response.IsSuccessStatusCode ? await response.Content.ReadAsStringAsync() : null;
    }

    public async Task LogoutAsync() => await _client.PostAsync("auth/logout", null);
    
    public async Task<LoginResultDto?> RefreshTokenAsync(string refreshToken)
    {
        var response = await _client.PostAsJsonAsync("auth/refresh", new
        {
            RefreshToken = refreshToken
        });

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<LoginResultDto>();
    }
}
