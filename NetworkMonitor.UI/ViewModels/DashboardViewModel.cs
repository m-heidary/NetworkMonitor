using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using NetworkMonitor.Core.Entities;
using NetworkMonitor.Core.Enums;
using NetworkMonitor.Data.Repositories;

namespace NetworkMonitor.UI.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    private readonly IServiceScopeFactory _scopeFactory;

    [ObservableProperty]
    private int _totalDevices;

    [ObservableProperty]
    private int _onlineCount;

    [ObservableProperty]
    private int _offlineCount;

    [ObservableProperty]
    private int _newlyDiscoveredCount;

    [ObservableProperty]
    private int _enabledSubnetCount;

    public ObservableCollection<TypeCountItem> DevicesByType { get; } = new();
    public ObservableCollection<DeviceChangeLog> RecentChanges { get; } = new();
    public ObservableCollection<Device> RecentDevices { get; } = new();

    public DashboardViewModel(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public override async Task OnNavigatedToAsync()
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var deviceRepo = scope.ServiceProvider.GetRequiredService<IDeviceRepository>();
            var changeLogRepo = scope.ServiceProvider.GetRequiredService<IChangeLogRepository>();
            var subnetRepo = scope.ServiceProvider.GetRequiredService<ISubnetRepository>();

            var devices = await deviceRepo.GetAllAsync();
            var subnets = await subnetRepo.GetEnabledSubnetsAsync();
            var changes = await changeLogRepo.GetRecentAsync(10);

            TotalDevices = devices.Count;
            OnlineCount = devices.Count(d => d.Status == DeviceStatus.Online);
            OfflineCount = devices.Count(d => d.Status == DeviceStatus.Offline);
            NewlyDiscoveredCount = devices.Count(d => d.Status == DeviceStatus.NewlyDiscovered);
            EnabledSubnetCount = subnets.Count;

            DevicesByType.Clear();
            foreach (var group in devices.GroupBy(d => d.Type).OrderByDescending(g => g.Count()))
            {
                DevicesByType.Add(new TypeCountItem
                {
                    Type = group.Key,
                    Count = group.Count()
                });
            }

            RecentChanges.Clear();
            foreach (var change in changes)
                RecentChanges.Add(change);

            RecentDevices.Clear();
            foreach (var device in devices.OrderByDescending(d => d.LastSeenUtc).Take(8))
                RecentDevices.Add(device);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"خطا در بارگذاری داشبورد: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}

public class TypeCountItem
{
    public DeviceType Type { get; set; }
    public int Count { get; set; }
}
