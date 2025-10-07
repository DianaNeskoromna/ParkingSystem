using ParkingAppMaui.Services;
using ParkingAppMaui.Views;

namespace ParkingAppMaui;

public partial class App : Application
{
    public App(StartupService startup, LotsPage lotsPage)
    {
        InitializeComponent();
        MainPage = new ContentPage { Content = new ActivityIndicator { IsRunning = true } };

        Task.Run(async () =>
        {
            try
            {
                var loginOk = await startup.EnsureDesktopLoginAsync();

                Dispatcher.Dispatch(() =>
                {
                    MainPage = loginOk
                        ? new NavigationPage(lotsPage)
                        : new ContentPage { Content = new Label { Text = "Authorization failed." } };
                });
            }
            catch (Exception ex)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    MainPage = new ContentPage
                    {
                        Content = new Label { Text = $"Crash: {ex.Message}" }
                    };
                });
            }
            
        });
    }
}