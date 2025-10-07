using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ParkingAppMaui.Dto;
using ParkingAppMaui.Services;

namespace ParkingAppMaui.ViewModels;

public class SpotOccupancyViewModel: INotifyPropertyChanged
{
    private readonly ApiService _api;
    private readonly ParkingSpotDto _spot;
    
    public ICommand CompleteSpotCommand { get; }

    private ObservableCollection<OccupancyDto> _occupancies;

    public ObservableCollection<OccupancyDto> Occupancies
    {
        get => _occupancies;
        set
        {
            _occupancies = value;
            OnPropertyChanged();
        }
    }
    
    public string Title => "Occupancy of " + _spot.SpotNumber + " in " + _spot.ParkingLot.Name;

    public SpotOccupancyViewModel(ApiService api, ParkingSpotDto spot)
    {
        _api = api;
        _spot = spot;
        CompleteSpotCommand = new Command<OccupancyDto>(async occupancy => await CompleteSpotAsync(occupancy));
    }
    
    public async Task LoadSpotOccupanciesAsync()
    {
        var occupancies = await _api.GetOccupancyBySpotAsync(_spot.Id);
        Occupancies = new ObservableCollection<OccupancyDto>(occupancies);
    }

    private async Task CompleteSpotAsync(OccupancyDto occupancy)
    {
        var confirmed = await Application.Current.MainPage.DisplayAlert("Complete", $"Release spot {occupancy.ParkingSpot.SpotNumber}?", "Yes", "No");
        if (!confirmed) return;

        var cost = await _api.CompleteOccupancyAsync(occupancy.ParkingSpot.Id);
        if (cost != null)
            await Application.Current.MainPage.DisplayAlert("Completed", $"Amount to be paid: {cost} CZK", "ОК");
        else
            await Application.Current.MainPage.DisplayAlert("Error", "Failed to complete", "ОК");

        await LoadSpotOccupanciesAsync();
    }
    
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}