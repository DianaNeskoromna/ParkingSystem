using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ParkingApp_Web.Dto;
using ParkingApp_Web.Service;

namespace ParkingApp_Web.Pages;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ApiService _api;

    public IndexModel(ApiService api) => _api = api;

    public List<ParkingLotDto> Lots { get; set; } = new();

    [BindProperty] public ParkingLotDto Lot { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        if (!User.Identity?.IsAuthenticated ?? true)
        {
            return RedirectToPage("/Login");
        }

        var accessToken = HttpContext.Request.Cookies["AccessToken"];
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            return RedirectToPage("/Login");
        }

        try
        {
            Lots = await _api.GetParkingLotsAsync();
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, "Unable to load parking lots.");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostSaveLotAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        CreateParkingLotDto createDto = new CreateParkingLotDto
        {
            Name = Lot.Name,
            Longitude = Lot.Longitude,
            Latitude = Lot.Latitude,
            HourlyRate = Lot.HourlyRate
        };

        if (Lot.Id == 0)
            await _api.CreateParkingLotAsync(createDto);
        else
            await _api.UpdateParkingLotAsync(Lot.Id, createDto);

        return RedirectToPage();
    }
}