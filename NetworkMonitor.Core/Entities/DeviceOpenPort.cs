namespace NetworkMonitor.Core.Entities;

public class DeviceOpenPort
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public Device Device { get; set; } = null!;

    public int PortNumber { get; set; }
    public string? ServiceName { get; set; }
    public bool IsFlaggedInsecure { get; set; }
    public DateTime DetectedAtUtc { get; set; }
}
