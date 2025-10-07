using Microsoft.Extensions.Logging;
using ParkingAppMaui.Services;
using ParkingAppMaui.Utils;
using ParkingAppMaui.ViewModels;
using ParkingAppMaui.Views;

namespace ParkingAppMaui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });
        
        builder.Services.AddHttpClient("ApiClient", client =>
        {
            client.BaseAddress = new Uri("http://localhost:5273/api/");
        });
        
        builder.Services.AddSingleton<AuthApiService>();
        builder.Services.AddTransient<AuthRetryHandler>();

        builder.Services.AddHttpClient("AuthorizedClient", client =>
            {
                client.BaseAddress = new Uri("http://localhost:5273/api/");
            })
            .AddHttpMessageHandler<AuthRetryHandler>();

        builder.Services.AddTransient<ApiService>(provider =>
        {
            var clientFactory = provider.GetRequiredService<IHttpClientFactory>();
            var httpClient = clientFactory.CreateClient("AuthorizedClient");

            var auth = provider.GetRequiredService<AuthApiService>();

            return new ApiService(httpClient);
        });
        
        builder.Services.AddSingleton<StartupService>();

        builder.Services.AddSingleton<LotsPage>();
        builder.Services.AddSingleton<LotsViewModel>();
        
        builder.Services.AddSingleton<SpotsPage>();
        builder.Services.AddSingleton<SpotsViewModel>();
        
        builder.Services.AddSingleton<LotHistoryPage>();
        builder.Services.AddSingleton<LotHistoryViewModel>();
        
        builder.Services.AddSingleton<LotOccupancyPage>();
        builder.Services.AddSingleton<LotOccupancyViewModel>();
        
        builder.Services.AddSingleton<SpotHistoryPage>();
        builder.Services.AddSingleton<SpotHistoryViewModel>();
        
        builder.Services.AddSingleton<SpotOccupancyPage>();
        builder.Services.AddSingleton<SpotOccupancyViewModel>();
        
        builder.Services.AddTransient<EditParkingLotDialog>();
        builder.Services.AddTransient<CreateLotDialog>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}