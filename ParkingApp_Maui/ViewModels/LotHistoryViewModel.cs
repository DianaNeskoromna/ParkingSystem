using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ParkingAppMaui.Dto;
using ParkingAppMaui.Services;

namespace ParkingAppMaui.ViewModels;

public class LotHistoryViewModel: INotifyPropertyChanged
{
    private readonly ApiService _api;
    private readonly ParkingLotDto _lot;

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
    
    public string Title => "History of " + _lot.Name;

    public LotHistoryViewModel(ApiService api, ParkingLotDto lot)
    {
        _api = api;
        _lot = lot;
    }
    
    public async Task LoadLotHisoriesAsync()
    {
        var histories = await _api.GetHistoryByLotAsync(_lot.Id);
        Histories = new ObservableCollection<HistoryDto>(histories);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}