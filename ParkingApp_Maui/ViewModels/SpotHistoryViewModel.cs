using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ParkingAppMaui.Dto;
using ParkingAppMaui.Services;

namespace ParkingAppMaui.ViewModels;

public class SpotHistoryViewModel: INotifyPropertyChanged
{
    private readonly ApiService _api;
    private readonly ParkingSpotDto _spot;

    private ObservableCollection<HistoryDto> _histories;

    public ObservableCollection<HistoryDto> Histories
    {
        get => _histories;
        set
        {
            _histories = value;
            OnPropertyChanged();
        }
    }
    
    public string Title => "History of " + _spot.SpotNumber + " in " + _spot.ParkingLot.Name;

    public SpotHistoryViewModel(ApiService api, ParkingSpotDto spot)
    {
        _api = api;
        _spot = spot;
    }
    
    public async Task LoadSpotHisoriesAsync()
    {
        var histories = await _api.GetHistoryBySpotAsync(_spot.Id);
        Histories = new ObservableCollection<HistoryDto>(histories);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}