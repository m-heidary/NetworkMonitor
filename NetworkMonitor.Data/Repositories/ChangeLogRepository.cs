using Microsoft.EntityFrameworkCore;
using NetworkMonitor.Core.Entities;
using NetworkMonitor.Data.Context;

namespace NetworkMonitor.Data.Repositories;

public class ChangeLogRepository : IChangeLogRepository
{
    private readonly NetworkMonitorDbContext _context;

    public ChangeLogRepository(NetworkMonitorDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(DeviceChangeLog log, CancellationToken ct = default)
    {
        await _context.DeviceChangeLogs.AddAsync(log, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<List<DeviceChangeLog>> GetUnsentNotificationsAsync(CancellationToken ct = default)
    {
        return await _context.DeviceChangeLogs
            .Include(l => l.Device)
            .Where(l => !l.NotificationSent)
            .OrderBy(l => l.OccurredAtUtc)
            .ToListAsync(ct);
    }

    public async Task MarkAsSentAsync(IEnumerable<int> logIds, CancellationToken ct = default)
    {
        var logs = await _context.DeviceChangeLogs
            .Where(l => logIds.Contains(l.Id))
            .ToListAsync(ct);

        foreach (var log in logs)
            log.NotificationSent = true;

        await _context.SaveChangesAsync(ct);
    }

    public async Task<List<DeviceChangeLog>> GetRecentAsync(int count = 100, CancellationToken ct = default)
    {
        return await _context.DeviceChangeLogs
            .Include(l => l.Device)
            .OrderByDescending(l => l.OccurredAtUtc)
            .Take(count)
            .ToListAsync(ct);
    }
}
