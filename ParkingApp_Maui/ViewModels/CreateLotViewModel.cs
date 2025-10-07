using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ParkingAppMaui.Dto;
using ParkingAppMaui.Services;

namespace ParkingAppMaui.ViewModels;

public class CreateLotViewModel : INotifyPropertyChanged
{
    private readonly ApiService _api;
    private readonly INavigation _nav;

    public string Name { get; set; } = "";
    public string Latitude { get; set; } = "";
    public string Longitude { get; set; } = "";
    public string HourlyRate { get; set; } = "";

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public CreateLotViewModel(ApiService api, INavigation nav)
    {
        _api = api;
        _nav = nav;
        SaveCommand = new Command(async () => await SaveAsync());
        CancelCommand = new Command(async () => await _nav.PopModalAsync());
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Name is empty", "OK");
            return;
        }
        
        if (string.IsNullOrWhiteSpace(Latitude))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Latitude is empty", "OK");
            return;
        }
        
        if (string.IsNullOrWhiteSpace(Longitude))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Longitude is empty", "OK");
            return;
        }
        
        if (string.IsNullOrWhiteSpace(HourlyRate))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Hourly Rate is empty", "OK");
            return;
        }

        CreateParkingLotDto? dto = null;
        
        try
        {
            dto = new CreateParkingLotDto
            {
                Name = Name,
                Latitude = double.Parse(Latitude),
                Longitude = double.Parse(Longitude),
                HourlyRate = decimal.Parse(HourlyRate)
            };
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", $"Failed to parse values: {ex.Message}", "OK");
            return;
        }

        var created = await _api.CreateParkingLotAsync(dto);
        if (created != null)
        {
            await Application.Current.MainPage.DisplayAlert("Done", "Parking lot was created", "OK");
            await _nav.PopModalAsync();
        }
        else
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Failed to create parking lot", "OK");
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
