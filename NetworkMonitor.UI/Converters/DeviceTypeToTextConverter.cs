using System.Globalization;
using System.Windows.Data;
using NetworkMonitor.Core.Enums;

namespace NetworkMonitor.UI.Converters;

public class DeviceTypeToTextConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not DeviceType type)
            return "نامشخص";

        return type switch
        {
            DeviceType.Workstation => "رایانه",
            DeviceType.Server => "سرور",
            DeviceType.Printer => "چاپگر",
            DeviceType.Router => "روتر",
            DeviceType.Switch => "سوئیچ",
            DeviceType.MobilePhone => "موبایل",
            DeviceType.IoTDevice => "IoT",
            DeviceType.AccessPoint => "Access Point",
            _ => "نامشخص"
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
