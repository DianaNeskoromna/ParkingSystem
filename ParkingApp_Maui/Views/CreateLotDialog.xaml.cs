using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingAppMaui.ViewModels;

namespace ParkingAppMaui.Views;

public partial class CreateLotDialog : ContentPage
{
    public CreateLotDialog(CreateLotViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}