using System.Globalization;
using System.Windows.Data;
using NetworkMonitor.Core.Enums;

namespace NetworkMonitor.UI.Converters;

public class DeviceStatusToTextConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not DeviceStatus status)
            return "نامشخص";

        return status switch
        {
            DeviceStatus.Online => "آنلاین",
            DeviceStatus.Offline => "آفلاین",
            DeviceStatus.NewlyDiscovered => "تازه کشف‌شده",
            _ => "نامشخص"
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
