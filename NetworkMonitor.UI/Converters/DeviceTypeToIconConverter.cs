using System;
using System.Globalization;
using System.Windows.Data;
using MaterialDesignThemes.Wpf;
using NetworkMonitor.Core.Enums;

namespace NetworkMonitor.UI.Converters
{
    public class DeviceTypeToIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not DeviceType type)
                return PackIconKind.HelpCircleOutline;

            return type switch
            {
                DeviceType.Workstation => PackIconKind.Monitor,
                DeviceType.Server => PackIconKind.Server,
                DeviceType.Printer => PackIconKind.Printer,
                DeviceType.Router => PackIconKind.Router,
                DeviceType.Switch => PackIconKind.Lan,
                DeviceType.MobilePhone => PackIconKind.MobilePhone,
                DeviceType.IoTDevice => PackIconKind.Chip,
                DeviceType.AccessPoint => PackIconKind.Wifi,
                DeviceType.Unknown => PackIconKind.HelpCircleOutline,
                _ => PackIconKind.HelpCircleOutline
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
