using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NetworkMonitor.Core.Interfaces;
using NetworkMonitor.Data.Repositories;

namespace NetworkMonitor.Service;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IServiceProvider _serviceProvider;

    public Worker(ILogger<Worker> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Network Monitor Service شروع شد.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var settingsRepo = scope.ServiceProvider.GetRequiredService<ISettingsRepository>();
                var scanner = scope.ServiceProvider.GetRequiredService<INetworkScannerService>();

                // خواندن فاصله اسکن از دیتابیس
                var settings = await settingsRepo.GetAsync();
                var intervalSeconds = settings?.ScanIntervalSeconds ?? 300;

                _logger.LogInformation("شروع اسکن شبکه...");
                await scanner.ScanAllSubnetsAsync(stoppingToken);
                _logger.LogInformation("اسکن تکمیل شد. اسکن بعدی در {Seconds} ثانیه.", intervalSeconds);

                await Task.Delay(TimeSpan.FromSeconds(intervalSeconds), stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطا در حلقه اسکن.");
                await Task.Delay(TimeSpan.FromSeconds(60), stoppingToken); // تأخیر ۶۰ ثانیه در صورت خطا
            }
        }

        _logger.LogInformation("Network Monitor Service متوقف شد.");
    }
}
