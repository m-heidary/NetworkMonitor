using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using NetworkMonitor.Core.Entities;
using NetworkMonitor.Core.Enums;
using NetworkMonitor.Data.Repositories;

namespace NetworkMonitor.UI.ViewModels;

public partial class DevicesViewModel : ViewModelBase
{
    private readonly IServiceScopeFactory _scopeFactory;

    public ObservableCollection<Device> Devices { get; } = new();
    public ICollectionView DevicesView { get; }

    [ObservableProperty]
    private Device? _selectedDevice;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private DeviceStatus? _statusFilter;

    [ObservableProperty]
    private string? _assignedUserName;

    [ObservableProperty]
    private string? _assignedDepartment;

    [ObservableProperty]
    private string? _notes;

    public DevicesViewModel(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
        DevicesView = CollectionViewSource.GetDefaultView(Devices);
        DevicesView.Filter = FilterDevice;
    }

    partial void OnSearchTextChanged(string value) => DevicesView.Refresh();
    partial void OnStatusFilterChanged(DeviceStatus? value) => DevicesView.Refresh();

    partial void OnSelectedDeviceChanged(Device? value)
    {
        SaveAssignmentCommand.NotifyCanExecuteChanged();

        if (value == null)
        {
            AssignedUserName = null;
            AssignedDepartment = null;
            Notes = null;
            return;
        }

        AssignedUserName = value.AssignedUserName;
        AssignedDepartment = value.AssignedDepartment;
        Notes = value.Notes;
    }

    private bool FilterDevice(object obj)
    {
        if (obj is not Device device)
            return false;

        if (StatusFilter.HasValue && device.Status != StatusFilter.Value)
            return false;

        if (string.IsNullOrWhiteSpace(SearchText))
            return true;

        var query = SearchText.Trim();
        return device.IpAddress.Contains(query, StringComparison.OrdinalIgnoreCase)
               || (device.Hostname?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false)
               || (device.MacAddress?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false)
               || (device.AssignedUserName?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false);
    }

    public override async Task OnNavigatedToAsync()
    {
        await LoadDevicesAsync();
    }

    [RelayCommand]
    private async Task LoadDevicesAsync()
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var deviceRepo = scope.ServiceProvider.GetRequiredService<IDeviceRepository>();
            var devices = await deviceRepo.GetAllAsync();

            Devices.Clear();
            foreach (var device in devices)
                Devices.Add(device);

            DevicesView.Refresh();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"خطا در بارگذاری دستگاه‌ها: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanSaveAssignment))]
    private async Task SaveAssignmentAsync()
    {
        if (SelectedDevice == null)
            return;

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var deviceRepo = scope.ServiceProvider.GetRequiredService<IDeviceRepository>();
            var changeLogRepo = scope.ServiceProvider.GetRequiredService<IChangeLogRepository>();

            var device = await deviceRepo.GetByIpAsync(SelectedDevice.IpAddress);
            if (device == null)
                return;

            var oldUser = device.AssignedUserName;
            device.AssignedUserName = AssignedUserName;
            device.AssignedDepartment = AssignedDepartment;
            device.Notes = Notes;

            await deviceRepo.UpdateAsync(device);

            if (oldUser != AssignedUserName)
            {
                await changeLogRepo.AddAsync(new DeviceChangeLog
                {
                    DeviceId = device.Id,
                    Type = ChangeType.UserAssignmentChanged,
                    OldValue = oldUser,
                    NewValue = AssignedUserName,
                    OccurredAtUtc = DateTime.UtcNow
                });
            }

            SelectedDevice.AssignedUserName = AssignedUserName;
            SelectedDevice.AssignedDepartment = AssignedDepartment;
            SelectedDevice.Notes = Notes;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"خطا در ذخیره: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool CanSaveAssignment() => SelectedDevice != null;

    [RelayCommand]
    private void ClearFilters()
    {
        SearchText = string.Empty;
        StatusFilter = null;
    }
}
