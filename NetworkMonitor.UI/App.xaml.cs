using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NetworkMonitor.Core.Interfaces;
using NetworkMonitor.Data;
using NetworkMonitor.Data.Context;
using NetworkMonitor.Data.Repositories;
using NetworkMonitor.Scanning.Services;
using NetworkMonitor.UI.Services;
using NetworkMonitor.UI.ViewModels;
using System.IO;
using System.Windows;

namespace NetworkMonitor.UI
{
    public partial class App : Application
    {
        private IHost? _host;

        public static IServiceProvider ServiceProvider =>
            ((App)Current)._host!.Services;

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    services.AddLogging(builder => builder.AddDebug());
                    ConfigureServices(services);
                })
                .Build();

            await _host.StartAsync();

            // اطمینان از اعمال Migrationها قبل از باز شدن پنجره اصلی
            using (var scope = _host.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<NetworkMonitorDbContext>();
                await dbContext.Database.MigrateAsync();
            }

            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            if (_host != null)
            {
                await _host.StopAsync();
                _host.Dispose();
            }

            base.OnExit(e);
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            // مسیر دیتابیس در %LocalAppData%
            var appDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "NetworkMonitor");

            Directory.CreateDirectory(appDataFolder);

            var dbPath = Path.Combine(appDataFolder, "networkmonitor.db");
            var connectionString = $"Data Source={dbPath}";

            // DbContext
            services.AddDbContext<NetworkMonitorDbContext>(options =>
                options.UseSqlite(connectionString));

            // Repositories
            services.AddScoped<IDeviceRepository, DeviceRepository>();
            services.AddScoped<ISubnetRepository, SubnetRepository>();
            services.AddScoped<IChangeLogRepository, ChangeLogRepository>();
            services.AddScoped<ISettingsRepository, SettingsRepository>();

            // Scanning Service
            services.AddScoped<INetworkScannerService, NetworkScannerService>();

            // Navigation Service
            services.AddSingleton<INavigationService, NavigationService>();

            // ViewModels
            services.AddSingleton<MainWindowViewModel>();
            services.AddTransient<DashboardViewModel>();
            services.AddTransient<DevicesViewModel>();
            services.AddTransient<SubnetsViewModel>();
            services.AddTransient<ChangeLogViewModel>();
            services.AddTransient<SettingsViewModel>();

            // Main Window
            services.AddSingleton<MainWindow>();
        }
    }
}
