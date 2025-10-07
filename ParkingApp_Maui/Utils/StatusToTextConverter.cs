using System.Globalization;

namespace ParkingAppMaui.Utils;

public class StatusToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value switch
        {
            0 => "To maintenance",    // Available
            2 => "Release",           // Maintenance
            1 => "Occupied",          // Optionally shown
            _ => ""
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}