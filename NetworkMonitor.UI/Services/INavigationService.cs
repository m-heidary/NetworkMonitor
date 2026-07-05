namespace NetworkMonitor.UI.Services;

public enum AppPage
{
    Dashboard,
    Devices,
    Subnets,
    ChangeLog,
    Settings
}

/// <summary>
/// سرویس ناوبری بین صفحات برنامه
/// </summary>
public interface INavigationService
{
    /// <summary>
    /// رویداد تغییر صفحه فعلی (ViewModel جدید)
    /// </summary>
    event Action<object>? CurrentViewModelChanged;

    AppPage CurrentPage { get; }

    Task NavigateToAsync(AppPage page);

    Task RefreshCurrentAsync();
}
