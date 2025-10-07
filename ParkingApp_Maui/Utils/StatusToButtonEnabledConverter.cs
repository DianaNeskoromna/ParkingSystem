using System.Globalization;

namespace ParkingAppMaui.Utils;

public class StatusToButtonEnabledConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value switch
        {
            0 => true,  // Available
            2 => true,  // Maintenance
            _ => false  // Occupied
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}