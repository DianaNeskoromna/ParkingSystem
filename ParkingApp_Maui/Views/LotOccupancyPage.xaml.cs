using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingAppMaui.ViewModels;

namespace ParkingAppMaui.Views;

public partial class LotOccupancyPage : ContentPage
{
    private readonly LotOccupancyViewModel _vm;
    
    public LotOccupancyPage(LotOccupancyViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }
    
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadLotOccupanciesAsync();
    }
}