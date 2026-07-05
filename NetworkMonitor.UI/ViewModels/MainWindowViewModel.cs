using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using NetworkMonitor.Core.Entities;
using NetworkMonitor.Core.Enums;
using NetworkMonitor.Core.Interfaces;
using NetworkMonitor.Data.Repositories;
using NetworkMonitor.UI.Services;

namespace NetworkMonitor.UI.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;
    private readonly IServiceScopeFactory _scopeFactory;

    [ObservableProperty]
    private object? _currentViewModel;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsScanButtonEnabled))]
    private AppPage _currentPage = AppPage.Dashboard;

    [ObservableProperty]
    private string _pageTitle = "داشبورد شبکه";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LastScanTimeText))]
    private DateTime? _lastScanTime;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsScanButtonEnabled))]
    private bool _isScanning;

    public string LastScanTimeText =>
        LastScanTime.HasValue
            ? $"آخرین اسکن: {LastScanTime.Value:yyyy/MM/dd HH:mm}"
            : "هنوز اسکنی انجام نشده";

    public bool IsScanButtonEnabled => !IsScanning;

    public MainWindowViewModel(INavigationService navigationService, IServiceScopeFactory scopeFactory)
    {
        _navigationService = navigationService;
        _scopeFactory = scopeFactory;
        _navigationService.CurrentViewModelChanged += OnNavigationViewModelChanged;
    }

    private void OnNavigationViewModelChanged(object viewModel)
    {
        CurrentViewModel = viewModel;
    }

    public async Task InitializeAsync()
    {
        await _navigationService.NavigateToAsync(AppPage.Dashboard);
    }

    [RelayCommand]
    private async Task NavigateAsync(string pageName)
    {
        if (!Enum.TryParse<AppPage>(pageName, out var page))
            return;

        CurrentPage = page;
        PageTitle = page switch
        {
            AppPage.Dashboard => "داشبورد شبکه",
            AppPage.Devices => "مدیریت دستگاه‌ها",
            AppPage.Subnets => "زیرشبکه‌های تحت پایش",
            AppPage.ChangeLog => "تاریخچه تغییرات",
            AppPage.Settings => "تنظیمات برنامه",
            _ => "Network Monitor"
        };

        await _navigationService.NavigateToAsync(page);
    }

    [RelayCommand(CanExecute = nameof(CanScanNow))]
    private async Task ScanNowAsync()
    {
        IsScanning = true;
        ScanNowCommand.NotifyCanExecuteChanged();
        ErrorMessage = null;

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var scanner = scope.ServiceProvider.GetRequiredService<INetworkScannerService>();
            await scanner.ScanAllSubnetsAsync();
            LastScanTime = DateTime.Now;
            await _navigationService.RefreshCurrentAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"خطا در اسکن: {ex.Message}";
        }
        finally
        {
            IsScanning = false;
            ScanNowCommand.NotifyCanExecuteChanged();
        }
    }

    private bool CanScanNow() => !IsScanning;

    [ObservableProperty]
    private string? _errorMessage;
}
