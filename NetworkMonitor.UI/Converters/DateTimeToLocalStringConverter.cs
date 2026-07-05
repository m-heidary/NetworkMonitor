using System.Globalization;
using System.Windows.Data;

namespace NetworkMonitor.UI.Converters;

public class DateTimeToLocalStringConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not DateTime dateTime)
            return "-";

        if (dateTime.Kind == DateTimeKind.Utc)
            dateTime = dateTime.ToLocalTime();

        var format = parameter as string ?? "yyyy/MM/dd HH:mm";
        return dateTime.ToString(format, CultureInfo.InvariantCulture);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
