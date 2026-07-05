using Microsoft.EntityFrameworkCore;
using NetworkMonitor.Core.Entities;
using NetworkMonitor.Data.Context;

namespace NetworkMonitor.Data.Repositories;

public class SettingsRepository : ISettingsRepository
{
    private readonly NetworkMonitorDbContext _context;

    public SettingsRepository(NetworkMonitorDbContext context)
    {
        _context = context;
    }

    public async Task<AppSettings> GetAsync(CancellationToken ct = default)
    {
        return await _context.AppSettings.FirstAsync(ct); // Singleton row
    }

    public async Task UpdateAsync(AppSettings settings, CancellationToken ct = default)
    {
        _context.AppSettings.Update(settings);
        await _context.SaveChangesAsync(ct);
    }
}
