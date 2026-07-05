using NetworkMonitor.Core.Entities;

namespace NetworkMonitor.Data.Repositories;

public interface ISettingsRepository
{
    Task<AppSettings> GetAsync(CancellationToken ct = default);
    Task UpdateAsync(AppSettings settings, CancellationToken ct = default);
}
