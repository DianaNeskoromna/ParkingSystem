using ParkingAppMaui.ViewModels;

namespace ParkingAppMaui.Views;

public partial class SpotsPage : ContentPage
{
    private readonly SpotsViewModel _vm;

    public SpotsPage(SpotsViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }
    
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadSpotsAsync();
    }
}