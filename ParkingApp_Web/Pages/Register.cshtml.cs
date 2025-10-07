using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ParkingApp_Web.Service;
using ParkingApp.Model;

namespace ParkingApp_Web.Pages;

public class RegisterModel : PageModel
{
    private readonly AuthApiService _api;

    public RegisterModel(AuthApiService api) => _api = api;

    [BindProperty] public RegisterDto RegisterData { get; set; } = new();

    public string? Message { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var result = await _api.RegisterAsync(RegisterData);
        if (result != null)
        {
            Message = "Registration successful!";
            return RedirectToPage("Login");
        }

        ModelState.AddModelError(string.Empty, "Registration failed.");
        return Page();
    }
}