using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ParkingApp_Web.Service;
using ParkingApp.Model;

namespace ParkingApp_Web.Pages;

public class LoginModel : PageModel
{
    private readonly AuthApiService _api;

    public LoginModel(AuthApiService api) => _api = api;

    [BindProperty]
    public LoginDto LoginData { get; set; } = new();

    [TempData]
    public string? Message { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        var loginResult = await _api.LoginAsync(LoginData);

        if (loginResult is not null && !string.IsNullOrWhiteSpace(loginResult.AccessToken))
        {
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(loginResult.AccessToken);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, loginResult.Username),
            };

            var role = token.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role || c.Type == "role")?.Value;
            if (!string.IsNullOrEmpty(role))
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var identity = new ClaimsIdentity(claims, "MyCookieAuth");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("MyCookieAuth", principal);

            HttpContext.Response.Cookies.Append("AccessToken", loginResult.AccessToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddMinutes(60)
            });

            if (!string.IsNullOrWhiteSpace(loginResult.RefreshToken))
            {
                HttpContext.Response.Cookies.Append("RefreshToken", loginResult.RefreshToken, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTimeOffset.UtcNow.AddDays(7)
                });
            }

            return RedirectToPage("/Index");
        }

        ModelState.AddModelError(string.Empty, "Invalid credentials.");
        return Page();
    }

}