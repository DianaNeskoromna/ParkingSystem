using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using ParkingApp_Web.Service;

namespace ParkingApp_Web.Config;

public class JwtAuthHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly AuthApiService _authApiService;

    public JwtAuthHandler(IHttpContextAccessor httpContextAccessor, AuthApiService authApiService)
    {
        _httpContextAccessor = httpContextAccessor;
        _authApiService = authApiService;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var context = _httpContextAccessor.HttpContext;

        var accessToken = context?.Request.Cookies["AccessToken"];
        if (!string.IsNullOrWhiteSpace(accessToken))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        }

        var response = await base.SendAsync(request, cancellationToken);

        if ((response.StatusCode == HttpStatusCode.Unauthorized ||
             response.StatusCode == HttpStatusCode.Forbidden ||
             (response.StatusCode == HttpStatusCode.NotFound && IsTokenExpired(accessToken))) &&
            await TryRefreshTokenAsync(context))
        {
            var newAccessToken = context?.Request.Cookies["AccessToken"];
            if (!string.IsNullOrWhiteSpace(newAccessToken))
            {
                var retryRequest = await CloneHttpRequestMessageAsync(request);
                retryRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newAccessToken);
                return await base.SendAsync(retryRequest, cancellationToken);
            }
        }

        return response;
    }

    private bool IsTokenExpired(string? token)
    {
        if (string.IsNullOrWhiteSpace(token)) return true;
        try
        {
            var payload = token.Split('.')[1];
            var padded = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
            var json = Encoding.UTF8.GetString(Convert.FromBase64String(padded));
            var exp = JsonDocument.Parse(json).RootElement.GetProperty("exp").GetInt64();
            return DateTimeOffset.UtcNow.ToUnixTimeSeconds() > exp;
        }
        catch
        {
            return true;
        }
    }

    private async Task<bool> TryRefreshTokenAsync(HttpContext? context)
    {
        var refreshToken = context?.Request.Cookies["RefreshToken"];
        if (string.IsNullOrWhiteSpace(refreshToken)) return false;

        try
        {
            var result = await _authApiService.RefreshTokenAsync(refreshToken);
            if (result is { AccessToken: not null })
            {
                context?.Response.Cookies.Append("AccessToken", result.AccessToken, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTimeOffset.UtcNow.AddMinutes(60)
                });

                if (!string.IsNullOrWhiteSpace(result.RefreshToken))
                {
                    context?.Response.Cookies.Append("RefreshToken", result.RefreshToken, new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Strict,
                        Expires = DateTimeOffset.UtcNow.AddDays(7)
                    });
                }

                return true;
            }
        }
        catch { }

        return false;
    }

    private static async Task<HttpRequestMessage> CloneHttpRequestMessageAsync(HttpRequestMessage request)
    {
        var clone = new HttpRequestMessage(request.Method, request.RequestUri)
        {
            Version = request.Version
        };

        if (request.Content != null)
        {
            var ms = new MemoryStream();
            await request.Content.CopyToAsync(ms);
            ms.Position = 0;
            clone.Content = new StreamContent(ms);
            foreach (var h in request.Content.Headers)
                clone.Content.Headers.Add(h.Key, h.Value);
        }

        foreach (var h in request.Headers)
            clone.Headers.TryAddWithoutValidation(h.Key, h.Value);

        return clone;
    }
}
