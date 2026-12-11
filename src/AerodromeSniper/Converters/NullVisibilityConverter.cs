// free signals: https://194-242-56-10.sslip.io/m/gh
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace AerodromeSniper.Converters;

public class NullVisibilityConverter : IValueConverter
{
    public bool Invert { get; set; }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var isNull = value is null;
        if (Invert) isNull = !isNull;
        return isNull ? Visibility.Collapsed : Visibility.Visible;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
