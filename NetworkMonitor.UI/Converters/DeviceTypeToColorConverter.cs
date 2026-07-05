using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using NetworkMonitor.Core.Enums;

namespace NetworkMonitor.UI.Converters
{
    public class DeviceTypeToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not DeviceType type)
                return (Color)ColorConverter.ConvertFromString("#9E9E9E");

            string hex = type switch
            {
                DeviceType.Workstation => "#2196F3",   // آبی
                DeviceType.Server => "#9C27B0",        // بنفش
                DeviceType.Printer => "#FF9800",       // نارنجی
                DeviceType.Router => "#2E7D32",        // سبز تیره
                DeviceType.Switch => "#4CAF50",        // سبز
                DeviceType.MobilePhone => "#E91E63",   // صورتی
                DeviceType.IoTDevice => "#00BCD4",     // فیروزه‌ای
                DeviceType.AccessPoint => "#03A9F4",   // آبی روشن
                DeviceType.Unknown => "#9E9E9E",       // خاکستری
                _ => "#9E9E9E"
            };

            return (Color)ColorConverter.ConvertFromString(hex);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
