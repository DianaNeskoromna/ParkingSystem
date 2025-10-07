using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ParkingAppMaui.Dto;
using ParkingAppMaui.Services;

namespace ParkingAppMaui.ViewModels;

public class EditParkingLotViewModel : INotifyPropertyChanged
{
    private readonly ApiService _api;
    private readonly INavigation _navigation;
    private ParkingLotDto _original;

    public string Name { get; set; }
    public decimal HourlyRate { get; set; }
    
    public double Latitude { get; set; }
    
    public double Longitude { get; set; }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public EditParkingLotViewModel(ApiService api, INavigation navigation, ParkingLotDto lot)
    {
        _api = api;
        _navigation = navigation;
        _original = lot;

        Name = lot.Name;
        HourlyRate = lot.HourlyRate;
        Latitude = lot.Latitude;
        Longitude = lot.Longitude;

        SaveCommand = new Command(async () => await SaveAsync());
        CancelCommand = new Command(async () => await CancelAsync());
    }

    private async Task SaveAsync()
    {
        await _api.UpdateParkingLotAsync(_original.Id, new CreateParkingLotDto
        {
            Name = Name,
            Latitude = Latitude,
            Longitude = Longitude,
            HourlyRate = HourlyRate
        });

        await _navigation.PopModalAsync();
    }
    
    private async Task CancelAsync()
    {
        await _navigation.PopModalAsync();
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
