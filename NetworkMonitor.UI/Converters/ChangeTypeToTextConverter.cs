using System.Globalization;
using System.Windows.Data;
using NetworkMonitor.Core.Entities;

namespace NetworkMonitor.UI.Converters;

public class ChangeTypeToTextConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not ChangeType type)
            return "تغییر نامشخص";

        return type switch
        {
            ChangeType.NewDeviceDiscovered => "دستگاه جدید کشف شد",
            ChangeType.DeviceWentOffline => "دستگاه آفلاین شد",
            ChangeType.DeviceCameOnline => "دستگاه آنلاین شد",
            ChangeType.IpAddressChanged => "تغییر آدرس IP",
            ChangeType.HostnameChanged => "تغییر نام میزبان",
            ChangeType.NewOpenPort => "پورت جدید باز شد",
            ChangeType.UserAssignmentChanged => "تغییر تخصیص کاربر",
            _ => "تغییر نامشخص"
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
