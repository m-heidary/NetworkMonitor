namespace NetworkMonitor.Core.Entities;

public class ScanSubnet
{
    public int Id { get; set; }
    public string SubnetCidr { get; set; } = string.Empty; // e.g. "192.168.1.0/24"
    public bool IsEnabled { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
