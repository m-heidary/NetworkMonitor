using Microsoft.Extensions.DependencyInjection;
using NetworkMonitor.UI.ViewModels;

namespace NetworkMonitor.UI.Services;

public class NavigationService : INavigationService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly Dictionary<AppPage, ViewModelBase> _cache = new();

    public event Action<object>? CurrentViewModelChanged;

    public AppPage CurrentPage { get; private set; } = AppPage.Dashboard;

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task NavigateToAsync(AppPage page)
    {
        // اطلاع به ViewModel قبلی برای پاکسازی (مثلاً توقف تایمر)
        if (_cache.TryGetValue(CurrentPage, out var previousVm))
        {
            await previousVm.OnNavigatedFromAsync();
        }

        if (!_cache.TryGetValue(page, out var viewModel))
        {
            viewModel = page switch
            {
                AppPage.Dashboard => _serviceProvider.GetRequiredService<DashboardViewModel>(),
                AppPage.Devices => _serviceProvider.GetRequiredService<DevicesViewModel>(),
                AppPage.Subnets => _serviceProvider.GetRequiredService<SubnetsViewModel>(),
                AppPage.ChangeLog => _serviceProvider.GetRequiredService<ChangeLogViewModel>(),
                AppPage.Settings => _serviceProvider.GetRequiredService<SettingsViewModel>(),
                _ => throw new ArgumentOutOfRangeException(nameof(page))
            };

            _cache[page] = viewModel;
        }

        CurrentPage = page;
        CurrentViewModelChanged?.Invoke(viewModel);

        await viewModel.OnNavigatedToAsync();
    }

    public async Task RefreshCurrentAsync()
    {
        if (_cache.TryGetValue(CurrentPage, out var viewModel))
            await viewModel.OnNavigatedToAsync();
    }
}
