using NetworkMonitor.Core.Enums;

namespace NetworkMonitor.Core.Entities;

public class Device
{
    public int Id { get; set; }

    // اطلاعات شبکه
    public string IpAddress { get; set; } = string.Empty;
    public string? MacAddress { get; set; }
    public string? MacVendor { get; set; }
    public string? Hostname { get; set; }

    // نوع و وضعیت
    public DeviceType Type { get; set; } = DeviceType.Unknown;
    public DeviceStatus Status { get; set; } = DeviceStatus.Unknown;

    // اطلاعات سیستم‌عامل
    public string? OperatingSystem { get; set; }
    public string? OsVersion { get; set; }

    // کاربر لاگین‌شده (از WMI)
    public string? LoggedInUser { get; set; }

    // اطلاعات Active Directory
    public string? AdDistinguishedName { get; set; }
    public string? AdOrganizationalUnit { get; set; }
    public bool IsInActiveDirectory { get; set; }

    // اطلاعات تخصیص دستی (توسط ادمین)
    public string? AssignedUserName { get; set; }
    public string? AssignedDepartment { get; set; }
    public string? Notes { get; set; }

    // زمان‌بندی
    public DateTime FirstSeenUtc { get; set; }
    public DateTime LastSeenUtc { get; set; }
    public DateTime? LastOfflineUtc { get; set; }

    // Latency (میلی‌ثانیه)
    public int? LatencyMs { get; set; }

    // ارتباطات
    public ICollection<DeviceOpenPort> OpenPorts { get; set; } = new List<DeviceOpenPort>();
    public ICollection<DeviceChangeLog> ChangeLogs { get; set; } = new List<DeviceChangeLog>();
}
