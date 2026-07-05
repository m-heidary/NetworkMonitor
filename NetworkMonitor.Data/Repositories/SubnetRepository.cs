using Microsoft.EntityFrameworkCore;
using NetworkMonitor.Core.Entities;
using NetworkMonitor.Data.Context;

namespace NetworkMonitor.Data.Repositories;

public class SubnetRepository : ISubnetRepository
{
    private readonly NetworkMonitorDbContext _context;

    public SubnetRepository(NetworkMonitorDbContext context)
    {
        _context = context;
    }

    public async Task<List<ScanSubnet>> GetEnabledSubnetsAsync()
    {
        return await _context.ScanSubnets
            .Where(s => s.IsEnabled)
            .ToListAsync();
    }

    public async Task<List<ScanSubnet>> GetAllAsync()
    {
        return await _context.ScanSubnets.ToListAsync();
    }

    public async Task AddAsync(ScanSubnet subnet)
    {
        await _context.ScanSubnets.AddAsync(subnet);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ScanSubnet subnet)
    {
        _context.ScanSubnets.Update(subnet);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var subnet = await _context.ScanSubnets.FindAsync(id);
        if (subnet != null)
        {
            _context.ScanSubnets.Remove(subnet);
            await _context.SaveChangesAsync();
        }
    }
}
