using NetworkMonitor.Core.Entities;

namespace NetworkMonitor.Data.Repositories;

public interface IDeviceRepository
{
    Task<Device?> GetByIpAsync(string ipAddress, CancellationToken ct = default);
    Task<Device?> GetByMacAsync(string macAddress, CancellationToken ct = default);
    Task<List<Device>> GetAllAsync(CancellationToken ct = default);
    Task<List<Device>> GetOnlineDevicesAsync(CancellationToken ct = default);
    Task AddAsync(Device device, CancellationToken ct = default);
    Task UpdateAsync(Device device, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
