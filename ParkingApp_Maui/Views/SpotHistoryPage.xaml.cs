using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingAppMaui.ViewModels;

namespace ParkingAppMaui.Views;

public partial class SpotHistoryPage : ContentPage
{
    private readonly SpotHistoryViewModel _vm;
    
    public SpotHistoryPage(SpotHistoryViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }
    
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadSpotHisoriesAsync();
    }
}