using System.Globalization;
using System.Windows.Data;

namespace NetworkMonitor.UI.Converters;

public class EnumToBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value == null || parameter == null)
            return false;

        return value.ToString() == parameter.ToString();
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isChecked && isChecked && parameter != null)
        {
            return Enum.Parse(typeof(NetworkMonitor.UI.Services.AppPage), parameter.ToString()!);
        }

        return Binding.DoNothing;
    }
}
