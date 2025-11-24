using System.Globalization;

namespace maui_issues;

public class IntToCornerRadiusConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int radius)
        {
            return new CornerRadius(radius);
        }
        return new CornerRadius(0);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is CornerRadius cornerRadius)
        {
            return (int)cornerRadius.TopLeft;
        }
        return 0;
    }
}