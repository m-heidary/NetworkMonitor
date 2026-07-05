using CommunityToolkit.Mvvm.ComponentModel;

namespace NetworkMonitor.UI.ViewModels;

/// <summary>
/// کلاس پایه برای تمام ViewModelها با قابلیت‌های مشترک (Loading, Busy state)
/// </summary>
public abstract class ViewModelBase : ObservableObject
{
    private bool _isBusy;
    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    private string? _errorMessage;
    public string? ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    /// <summary>
    /// فراخوانی می‌شود وقتی صفحه فعال/نمایش داده می‌شود (برای بارگذاری داده)
    /// </summary>
    public virtual Task OnNavigatedToAsync() => Task.CompletedTask;

    /// <summary>
    /// فراخوانی می‌شود وقتی از صفحه خارج می‌شویم (برای پاکسازی/توقف تایمر و ...)
    /// </summary>
    public virtual Task OnNavigatedFromAsync() => Task.CompletedTask;
}
