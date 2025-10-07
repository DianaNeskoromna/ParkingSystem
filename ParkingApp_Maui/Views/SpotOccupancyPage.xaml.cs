using ParkingAppMaui.ViewModels;

namespace ParkingAppMaui.Views;

public partial class SpotOccupancyPage : ContentPage
{
    private readonly SpotOccupancyViewModel _vm;
    
    public SpotOccupancyPage(SpotOccupancyViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }
    
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadSpotOccupanciesAsync();
    }
}