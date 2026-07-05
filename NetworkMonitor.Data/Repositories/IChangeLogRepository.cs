using NetworkMonitor.Core.Entities;

namespace NetworkMonitor.Data.Repositories;

public interface IChangeLogRepository
{
    Task AddAsync(DeviceChangeLog log, CancellationToken ct = default);
    Task<List<DeviceChangeLog>> GetUnsentNotificationsAsync(CancellationToken ct = default);
    Task MarkAsSentAsync(IEnumerable<int> logIds, CancellationToken ct = default);

    Task<List<DeviceChangeLog>> GetRecentAsync(int count = 100, CancellationToken ct = default);
}
