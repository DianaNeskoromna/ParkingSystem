using ParkingAppMaui.ViewModels;

namespace ParkingAppMaui.Views;

public partial class EditParkingLotDialog : ContentPage
{
    public EditParkingLotDialog(EditParkingLotViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}