using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using NetworkMonitor.Core.Enums;

namespace NetworkMonitor.UI.Converters;

public class DeviceStatusToBrushConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not DeviceStatus status)
            return Application.Current.FindResource("StatusUnknownBrush");

        return status switch
        {
            DeviceStatus.Online => Application.Current.FindResource("StatusOnlineBrush"),
            DeviceStatus.Offline => Application.Current.FindResource("StatusOfflineBrush"),
            DeviceStatus.NewlyDiscovered => Application.Current.FindResource("StatusNewlyDiscoveredBrush"),
            _ => Application.Current.FindResource("StatusUnknownBrush")
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
