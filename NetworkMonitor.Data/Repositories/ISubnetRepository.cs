using NetworkMonitor.Core.Entities;

namespace NetworkMonitor.Data.Repositories;

public interface ISubnetRepository
{
    Task<List<ScanSubnet>> GetEnabledSubnetsAsync();
    Task<List<ScanSubnet>> GetAllAsync();
    Task AddAsync(ScanSubnet subnet);
    Task UpdateAsync(ScanSubnet subnet);
    Task DeleteAsync(int id);
}
