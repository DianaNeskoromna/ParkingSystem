using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ParkingAppMaui.Dto;
using ParkingAppMaui.Services;
using ParkingAppMaui.Views;

namespace ParkingAppMaui.ViewModels;

public class LotsViewModel : INotifyPropertyChanged
{
    private readonly ApiService _api;

    private ObservableCollection<ParkingLotDto> _lots;

    public ObservableCollection<ParkingLotDto> Lots
    {
        get => _lots;
        set
        {
            _lots = value;
            OnPropertyChanged();
        }
    }
    public ICommand CreateLotCommand { get; }
    public ICommand UpdateLotCommand { get; }
    public ICommand ShowSpotsCommand { get; }
    public ICommand ShowHistoryCommand { get; }
    public ICommand ShowOccupancyCommand { get; }

    public LotsViewModel(ApiService api)
    {
        _api = api;
        CreateLotCommand = new Command(async () =>
        {
            var nav = Application.Current?.MainPage?.Navigation;
            if (nav == null) return;

            var vm = new CreateLotViewModel(_api, nav);
            var page = new CreateLotDialog(vm);
            await nav.PushModalAsync(page);
        });
        
        UpdateLotCommand = new Command<ParkingLotDto>(async (lot) =>
        {
            var nav = Application.Current?.MainPage?.Navigation;
            if (nav == null) return;

            var vm = new EditParkingLotViewModel(_api, nav, lot);
            var page = new EditParkingLotDialog(vm);
            await nav.PushModalAsync(page);
        });
        
        ShowSpotsCommand = new Command<ParkingLotDto>(async (lot) =>
        {
            var nav = Application.Current?.MainPage?.Navigation;
            if (nav == null) return;

            var vm = new SpotsViewModel(_api, lot);
            var page = new SpotsPage(vm);
            await nav.PushAsync(page);
        });
        
        ShowHistoryCommand = new Command<ParkingLotDto>(async (lot) =>
        {
            var nav = Application.Current?.MainPage?.Navigation;
            if (nav == null) return;

            var vm = new LotHistoryViewModel(_api, lot);
            var page = new LotHistoryPage(vm);
            await nav.PushAsync(page);
        });
        
        ShowOccupancyCommand = new Command<ParkingLotDto>(async (lot) =>
        {
            var nav = Application.Current?.MainPage?.Navigation;
            if (nav == null) return;
            var vm = new LotOccupancyViewModel(_api, lot);
            var page = new LotOccupancyPage(vm);
            await nav.PushAsync(page);
        });

    }

    public async Task LoadLotsAsync()
    {
        var lots = await _api.GetParkingLotsAsync();
        Lots = new ObservableCollection<ParkingLotDto>(lots);
    }
    
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
