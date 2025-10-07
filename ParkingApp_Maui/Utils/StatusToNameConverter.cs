using System.Globalization;

namespace ParkingAppMaui.Utils;

public class StatusToNameConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value switch
        {
            0 => "Available",
            1 => "Occupied",
            2 => "Maintenance",
            _ => "Unknown"
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}