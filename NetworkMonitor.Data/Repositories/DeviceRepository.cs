using Microsoft.EntityFrameworkCore;
using NetworkMonitor.Core.Entities;
using NetworkMonitor.Core.Enums;
using NetworkMonitor.Data.Context;

namespace NetworkMonitor.Data.Repositories;

public class DeviceRepository : IDeviceRepository
{
    private readonly NetworkMonitorDbContext _context;

    public DeviceRepository(NetworkMonitorDbContext context)
    {
        _context = context;
    }

    public async Task<Device?> GetByIpAsync(string ipAddress, CancellationToken ct = default)
    {
        return await _context.Devices
            .Include(d => d.OpenPorts)
            .FirstOrDefaultAsync(d => d.IpAddress == ipAddress, ct);
    }

    public async Task<Device?> GetByMacAsync(string macAddress, CancellationToken ct = default)
    {
        return await _context.Devices
            .Include(d => d.OpenPorts)
            .FirstOrDefaultAsync(d => d.MacAddress == macAddress, ct);
    }

    public async Task<List<Device>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.Devices
            .Include(d => d.OpenPorts)
            .OrderBy(d => d.IpAddress)
            .ToListAsync(ct);
    }

    public async Task<List<Device>> GetOnlineDevicesAsync(CancellationToken ct = default)
    {
        return await _context.Devices
            .Where(d => d.Status == DeviceStatus.Online)
            .Include(d => d.OpenPorts)
            .ToListAsync(ct);
    }

    public async Task AddAsync(Device device, CancellationToken ct = default)
    {
        await _context.Devices.AddAsync(device, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Device device, CancellationToken ct = default)
    {
        _context.Devices.Update(device);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var device = await _context.Devices.FindAsync(new object[] { id }, ct);
        if (device != null)
        {
            _context.Devices.Remove(device);
            await _context.SaveChangesAsync(ct);
        }
    }
}
