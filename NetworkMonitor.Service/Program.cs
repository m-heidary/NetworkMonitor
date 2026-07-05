using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NetworkMonitor.Core.Interfaces;
using NetworkMonitor.Data.Context;
using NetworkMonitor.Data.Repositories;
using NetworkMonitor.Scanning.Services;
using NetworkMonitor.Service;

var builder = Host.CreateDefaultBuilder(args)
    .UseWindowsService(options =>
    {
        options.ServiceName = "NetworkMonitor Service";
    })
    .ConfigureServices((context, services) =>
    {
        // تنظیم مسیر دیتابیس
        var dbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "NetworkMonitor",
            "Data",
            "networkmonitor.db"
        );

        var dbDirectory = Path.GetDirectoryName(dbPath);
        if (!Directory.Exists(dbDirectory))
        {
            Directory.CreateDirectory(dbDirectory!);
        }

        // ثبت DbContext
        services.AddDbContext<NetworkMonitorDbContext>(options =>
            options.UseSqlite($"Data Source={dbPath}"));

        // ثبت Repositories
        services.AddScoped<IDeviceRepository, DeviceRepository>();
        services.AddScoped<IChangeLogRepository, ChangeLogRepository>();
        services.AddScoped<ISettingsRepository, SettingsRepository>();
        services.AddScoped<ISubnetRepository, SubnetRepository>();

        // ثبت Scanner Service
        services.AddScoped<INetworkScannerService, NetworkScannerService>();

        // ثبت Worker
        services.AddHostedService<Worker>();
    });

var host = builder.Build();
await host.RunAsync();
