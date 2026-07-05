using Microsoft.EntityFrameworkCore;
using NetworkMonitor.Core.Entities;

namespace NetworkMonitor.Data.Context;

public class NetworkMonitorDbContext : DbContext
{
    public NetworkMonitorDbContext(DbContextOptions<NetworkMonitorDbContext> options)
        : base(options)
    {
    }

    public DbSet<Device> Devices => Set<Device>();
    public DbSet<DeviceOpenPort> DeviceOpenPorts => Set<DeviceOpenPort>();
    public DbSet<DeviceChangeLog> DeviceChangeLogs => Set<DeviceChangeLog>();
    public DbSet<AppSettings> AppSettings => Set<AppSettings>();
    public DbSet<ScanSubnet> ScanSubnets => Set<ScanSubnet>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Device
        modelBuilder.Entity<Device>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.IpAddress).IsUnique();
            entity.Property(e => e.MacAddress).HasMaxLength(17);
            entity.Property(e => e.Hostname).HasMaxLength(255);
            entity.Property(e => e.MacVendor).HasMaxLength(255);
            entity.Property(e => e.AssignedUserName).HasMaxLength(255);
            entity.Property(e => e.AssignedDepartment).HasMaxLength(255);

            entity.HasMany(d => d.OpenPorts)
                .WithOne(p => p.Device)
                .HasForeignKey(p => p.DeviceId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(d => d.ChangeLogs)
                .WithOne(c => c.Device)
                .HasForeignKey(c => c.DeviceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // AppSettings seed
        modelBuilder.Entity<AppSettings>().HasData(new AppSettings
        {
            Id = 1,
            ScanIntervalSeconds = 300
        });

        // ScanSubnet seed
        modelBuilder.Entity<ScanSubnet>().HasData(new ScanSubnet
        {
            Id = 1,
            SubnetCidr = "192.168.1.0/24",
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        });
    }
}
