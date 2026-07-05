using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace NetworkMonitor.Data.Context;

public class NetworkMonitorDbContextFactory : IDesignTimeDbContextFactory<NetworkMonitorDbContext>
{
    public NetworkMonitorDbContext CreateDbContext(string[] args)
    {
        var dbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "NetworkMonitor", "Data", "networkmonitor.db"
        );

        Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

        var optionsBuilder = new DbContextOptionsBuilder<NetworkMonitorDbContext>();
        optionsBuilder.UseSqlite($"Data Source={dbPath}");

        return new NetworkMonitorDbContext(optionsBuilder.Options);
    }
}

