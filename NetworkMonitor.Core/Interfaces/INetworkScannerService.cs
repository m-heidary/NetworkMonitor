using NetworkMonitor.Core.Entities;

namespace NetworkMonitor.Core.Interfaces;

public interface INetworkScannerService
{
    /// <summary>
    /// اسکن کامل تمام Subnet‌های فعال
    /// </summary>
    Task ScanAllSubnetsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// اسکن یک Subnet خاص (CIDR format)
    /// </summary>
    Task<List<Device>> ScanSubnetAsync(string subnetCidr, CancellationToken cancellationToken = default);
}
