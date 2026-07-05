namespace NetworkMonitor.Core.Entities;

public class DeviceChangeLog
{
    public int Id { get; set; }

    public int DeviceId { get; set; }
    public Device? Device { get; set; }

    public ChangeType Type { get; set; }

    public string? OldValue { get; set; }
    public string? NewValue { get; set; }

    public DateTime OccurredAtUtc { get; set; }

    public bool NotificationSent { get; set; }
}

public enum ChangeType
{
    NewDeviceDiscovered,
    DeviceWentOffline,
    DeviceCameOnline,
    IpAddressChanged,
    HostnameChanged,
    NewOpenPort,
    UserAssignmentChanged
}
