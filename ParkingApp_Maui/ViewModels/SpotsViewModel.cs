using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ParkingAppMaui.Dto;
using ParkingAppMaui.Services;
using ParkingAppMaui.Views;

namespace ParkingAppMaui.ViewModels;

public class SpotsViewModel : INotifyPropertyChanged
{
    private readonly ApiService _api;
    private readonly ParkingLotDto _lot;

    private ObservableCollection<ParkingSpotDto> _spots;

    public ObservableCollection<ParkingSpotDto> Spots
    {
        get => _spots;
        set
        {
            _spots = value;
            OnPropertyChanged();
        }
    }
    
    private bool _hasSpots;
    public bool HasSpots
    {
        get => _hasSpots;
        set
        {
            _hasSpots = value;
            OnPropertyChanged();
        }
    }
    
    public string Title => _lot.Name + ": " + _lot.HourlyRate + " CZK/hour";
    public ICommand AssignRandomCommand { get; }
    public ICommand ToggleMaintenanceCommand { get; }
    public ICommand CreateSpotCommand { get; }
    public ICommand CompleteSpotCommand { get; }
    public ICommand ViewSpotHistoryCommand { get; }
    public ICommand ViewSpotOccupancyCommand { get; }

    public SpotsViewModel(ApiService api, ParkingLotDto lot)
    {
        _api = api;
        _lot = lot;

        AssignRandomCommand = new Command(async () => await AssignRandomAsync());
        ToggleMaintenanceCommand = new Command<ParkingSpotDto>(async spot => await ToggleMaintenanceAsync(spot));
        CreateSpotCommand = new Command(async () => await CreateSpotAsync());
        CompleteSpotCommand = new Command<ParkingSpotDto>(async spot => await CompleteSpotAsync(spot));
        ViewSpotHistoryCommand = new Command<ParkingSpotDto>(async (spot) =>
        {
            var nav = Application.Current?.MainPage?.Navigation;
            if (nav == null) return;

            var vm = new SpotHistoryViewModel(_api, spot);
            var page = new SpotHistoryPage(vm);
            await nav.PushAsync(page);
        });
        ViewSpotOccupancyCommand = new Command<ParkingSpotDto>(async (spot) =>
        {
            var nav = Application.Current?.MainPage?.Navigation;
            if (nav == null) return;
            var vm = new SpotOccupancyViewModel(_api, spot);
            var page = new SpotOccupancyPage(vm);
            await nav.PushAsync(page);
        });

    }

    public async Task LoadSpotsAsync()
    {
        var spots = await _api.GetSpotsByLotIdAsync(_lot.Id);

        Spots = new ObservableCollection<ParkingSpotDto>(spots);
        HasSpots = spots.Count > 0;
    }
    
    private async Task CreateSpotAsync()
    {
        try
        {
            await _api.CreateSpotAsync(_lot.Id);
            await LoadSpotsAsync();
            await Application.Current.MainPage.DisplayAlert("Success", $"Created new parking spot for {_lot.Name}", "OK");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[CreateSpotAsync] Error: {ex.Message}");
            await Application.Current.MainPage.DisplayAlert("Error", $"{ex.Message}", "OK");
        }
    }

    private async Task AssignRandomAsync()
    {
        string plate = await Application.Current.MainPage.DisplayPromptAsync("Assign", "Enter car plate number:");
        if (string.IsNullOrWhiteSpace(plate)) return;

        ParkingSpotDto? result = null;
        try
        {
            result = await _api.OccupyRandomAsync(_lot.Id, plate);
        }
        catch (InvalidOperationException ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", $"Plate: {plate} already occupied place", "OK");
            return;
        }
        if (result != null)
        {
            await Application.Current.MainPage.DisplayAlert("Success", $"Spot assigned: {result.SpotNumber}", "OK");
            await LoadSpotsAsync();
        }
        else
        {
            await Application.Current.MainPage.DisplayAlert("Error", "No available spots", "OK");
        }
    }
    
    private async Task CompleteSpotAsync(ParkingSpotDto spot)
    {
        var confirmed = await Application.Current.MainPage.DisplayAlert("Complete", $"Release spot {spot.SpotNumber}?", "Yes", "No");
        if (!confirmed) return;

        var cost = await _api.CompleteOccupancyAsync(spot.Id);
        if (cost != null)
            await Application.Current.MainPage.DisplayAlert("Completed", $"Amount to be paid: {cost} CZK", "ОК");
        else
            await Application.Current.MainPage.DisplayAlert("Error", "Failed to complete", "ОК");

        await LoadSpotsAsync();
    }

    private async Task ToggleMaintenanceAsync(ParkingSpotDto spot)
    {
        if (spot.Status == 0) // Available → To maintenance
            await _api.MarkSpotMaintenanceAsync(spot.Id);
        else if (spot.Status == 2) // Maintenance → Release
            await _api.ReleaseFromMaintenanceAsync(spot.Id);

        await LoadSpotsAsync();
    }

    private async Task ViewLotOccupancyAsync()
    {
        await Application.Current.MainPage.DisplayAlert("Lot Occupancy", $"View occupancy for lot ID {_lot.Id}", "OK");
        // TODO: Implement actual navigation or data display
    }

    private async Task ViewSpotHistoryAsync(ParkingSpotDto spot)
    {
        await Application.Current.MainPage.DisplayAlert("Spot History", $"View history for spot {spot.SpotNumber}", "OK");
        // TODO: Implement actual navigation or data display
    }

    private async Task ViewSpotOccupancyAsync(ParkingSpotDto spot)
    {
        await Application.Current.MainPage.DisplayAlert("Spot Occupancy", $"View occupancy for spot {spot.SpotNumber}", "OK");
        // TODO: Implement actual navigation or data display
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
