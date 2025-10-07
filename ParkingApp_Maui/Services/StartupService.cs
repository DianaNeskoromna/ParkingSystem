using ParkingAppMaui.Utils;

namespace ParkingAppMaui.Services;

public class StartupService
{
    private readonly AuthApiService _api;

    public StartupService(AuthApiService api) => _api = api;

    public async Task<bool> EnsureDesktopLoginAsync()
    {
        var token = Preferences.Get("accessToken", null);

        if (!string.IsNullOrEmpty(token) && JwtHelper.IsTokenValid(token))
        {
            _api.SetToken(token);
            return true;
        }

        var refreshed = await _api.RefreshAccessTokenAsync();
        if (refreshed)
            return true;

        return await _api.DesktopLoginAsync();
    }
}
