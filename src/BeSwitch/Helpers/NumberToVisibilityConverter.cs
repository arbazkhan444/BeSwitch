using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BeSwitch.Helpers;

/// <summary>
/// Converts a number to Visibility. Shows if number > 0 and <= 9.
/// </summary>
public class NumberToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int number && number > 0 && number <= 9)
            return Visibility.Visible;
        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
