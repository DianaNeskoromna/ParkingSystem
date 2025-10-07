using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingAppMaui.ViewModels;

namespace ParkingAppMaui.Views;

public partial class LotsPage : ContentPage
{
    private readonly LotsViewModel _vm;
    
    public LotsPage(LotsViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }
    
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadLotsAsync();
    }
}