using System.Net.Http.Headers;
using System.Net.Http.Json;
using ParkingAppMaui.Dto;

namespace ParkingAppMaui.Services;

public class AuthApiService
{
    private readonly HttpClient _http;

    public AuthApiService(IHttpClientFactory httpClientFactory)
    {
        _http = httpClientFactory.CreateClient("ApiClient");
    }

    // Auth
    public async Task<bool> DesktopLoginAsync()
    {
        var response = await _http.PostAsync("auth/desktop-login", null);

        if (!response.IsSuccessStatusCode)
            return false;

        var result = await response.Content.ReadFromJsonAsync<LoginResultDto>();
        if (result?.AccessToken is null)
            return false;
        
        Preferences.Set("accessToken", result.AccessToken);
        Preferences.Set("refreshToken", result.RefreshToken);
        Preferences.Set("username", result.Username);
        SetToken(result.AccessToken);

        return true;
    }

    public async Task<bool> RefreshAccessTokenAsync()
    {
        var refreshToken = Preferences.Get("refreshToken", null);
        var username = Preferences.Get("username", null);

        if (string.IsNullOrEmpty(refreshToken) || string.IsNullOrEmpty(username))
            return false;

        var response = await _http.PostAsJsonAsync("auth/refresh", new
        {
            Username = username,
            RefreshToken = refreshToken
        });

        if (!response.IsSuccessStatusCode)
            return false;

        var json = await response.Content.ReadFromJsonAsync<LoginResultDto>();
        if (string.IsNullOrWhiteSpace(json?.AccessToken)) return false;

        Preferences.Set("accessToken", json.AccessToken);
        SetToken(json.AccessToken);
        return true;
    }


    public void SetToken(string token)
    {
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }
}