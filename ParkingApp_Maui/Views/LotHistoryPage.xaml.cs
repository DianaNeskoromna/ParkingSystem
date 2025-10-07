using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingAppMaui.ViewModels;

namespace ParkingAppMaui.Views;

public partial class LotHistoryPage : ContentPage
{
    private readonly LotHistoryViewModel _vm;
    
    public LotHistoryPage(LotHistoryViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }
    
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadLotHisoriesAsync();
    }
}