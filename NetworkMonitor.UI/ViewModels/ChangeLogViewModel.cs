using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using NetworkMonitor.Core.Entities;
using NetworkMonitor.Data.Repositories;

namespace NetworkMonitor.UI.ViewModels;

public partial class ChangeLogViewModel : ViewModelBase
{
    private readonly IServiceScopeFactory _scopeFactory;

    public ObservableCollection<DeviceChangeLog> ChangeLogs { get; } = new();

    [ObservableProperty]
    private ChangeType? _typeFilter;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private int _displayCount = 100;

    public ChangeLogViewModel(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public override async Task OnNavigatedToAsync()
    {
        await LoadChangeLogsAsync();
    }

    partial void OnTypeFilterChanged(ChangeType? value) => _ = LoadChangeLogsAsync();
    partial void OnSearchTextChanged(string value) => _ = LoadChangeLogsAsync();
    partial void OnDisplayCountChanged(int value) => _ = LoadChangeLogsAsync();

    [RelayCommand]
    private async Task LoadChangeLogsAsync()
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var changeLogRepo = scope.ServiceProvider.GetRequiredService<IChangeLogRepository>();
            var logs = await changeLogRepo.GetRecentAsync(DisplayCount);

            ChangeLogs.Clear();

            var filtered = logs.AsEnumerable();

            if (TypeFilter.HasValue)
                filtered = filtered.Where(l => l.Type == TypeFilter.Value);

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var query = SearchText.Trim();
                filtered = filtered.Where(l =>
                    (l.Device?.IpAddress?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false)
                    || (l.Device?.Hostname?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false)
                    || (l.OldValue?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false)
                    || (l.NewValue?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false));
            }

            foreach (var log in filtered)
                ChangeLogs.Add(log);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"خطا در بارگذاری تاریخچه: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void ClearFilters()
    {
        TypeFilter = null;
        SearchText = string.Empty;
    }
}
