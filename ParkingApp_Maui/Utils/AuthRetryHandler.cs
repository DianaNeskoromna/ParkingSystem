using System.Net;
using System.Net.Http.Headers;
using ParkingAppMaui.Services;

namespace ParkingAppMaui.Utils;

public class AuthRetryHandler : DelegatingHandler
{
    private readonly AuthApiService _api;

    public AuthRetryHandler(AuthApiService api)
    {
        _api = api;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var accessToken = Preferences.Get("accessToken", null);

        if (!string.IsNullOrEmpty(accessToken))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        }

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized ||
             response.StatusCode == HttpStatusCode.Forbidden ||
             (response.StatusCode == HttpStatusCode.NotFound)
            && !JwtHelper.IsTokenValid(accessToken))
        {
            var refreshed = await _api.RefreshAccessTokenAsync();
            if (refreshed)
            {
                var newToken = Preferences.Get("accessToken", null);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newToken);

                response.Dispose();
                response = await base.SendAsync(CloneRequest(request), cancellationToken);
            }
        }

        return response;
    }

    private HttpRequestMessage CloneRequest(HttpRequestMessage request)
    {
        var clone = new HttpRequestMessage(request.Method, request.RequestUri);

        if (request.Content != null)
        {
            var ms = new MemoryStream();
            request.Content.CopyToAsync(ms).Wait();
            ms.Position = 0;
            clone.Content = new StreamContent(ms);

            foreach (var h in request.Content.Headers)
                clone.Content.Headers.Add(h.Key, h.Value);
        }

        foreach (var header in request.Headers)
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);

        return clone;
    }
}