using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using NetworkMonitor.Core.Entities;
using NetworkMonitor.Data.Repositories;

namespace NetworkMonitor.UI.ViewModels;

public partial class SubnetsViewModel : ViewModelBase
{
    private static readonly Regex CidrRegex = new(
        @"^(\d{1,3}\.){3}\d{1,3}/([0-9]|[1-2][0-9]|3[0-2])$",
        RegexOptions.Compiled);

    private readonly IServiceScopeFactory _scopeFactory;

    public ObservableCollection<ScanSubnet> Subnets { get; } = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(UpdateSubnetCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteSubnetCommand))]
    [NotifyCanExecuteChangedFor(nameof(ToggleEnabledCommand))]
    private ScanSubnet? _selectedSubnet;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddSubnetCommand))]
    private string _newSubnetCidr = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(UpdateSubnetCommand))]
    private string? _editSubnetCidr;

    public SubnetsViewModel(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public override async Task OnNavigatedToAsync()
    {
        await LoadSubnetsAsync();
    }

    partial void OnSelectedSubnetChanged(ScanSubnet? value)
    {
        EditSubnetCidr = value?.SubnetCidr;
    }

    [RelayCommand]
    private async Task LoadSubnetsAsync()
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var subnetRepo = scope.ServiceProvider.GetRequiredService<ISubnetRepository>();
            var subnets = await subnetRepo.GetAllAsync();

            Subnets.Clear();
            foreach (var subnet in subnets.OrderBy(s => s.SubnetCidr))
                Subnets.Add(subnet);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"خطا در بارگذاری زیرشبکه‌ها: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanAddSubnet))]
    private async Task AddSubnetAsync()
    {
        if (!IsValidCidr(NewSubnetCidr))
        {
            ErrorMessage = "فرمت CIDR نامعتبر است. مثال: 192.168.1.0/24";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var subnetRepo = scope.ServiceProvider.GetRequiredService<ISubnetRepository>();

            if (Subnets.Any(s => s.SubnetCidr.Equals(NewSubnetCidr.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                ErrorMessage = "این زیرشبکه قبلاً ثبت شده است.";
                return;
            }

            var subnet = new ScanSubnet
            {
                SubnetCidr = NewSubnetCidr.Trim(),
                IsEnabled = true,
                CreatedAtUtc = DateTime.UtcNow
            };

            await subnetRepo.AddAsync(subnet);
            NewSubnetCidr = string.Empty;
            await LoadSubnetsAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"خطا در افزودن زیرشبکه: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool CanAddSubnet() => !string.IsNullOrWhiteSpace(NewSubnetCidr);

    [RelayCommand(CanExecute = nameof(CanUpdateSubnet))]
    private async Task UpdateSubnetAsync()
    {
        if (SelectedSubnet == null || string.IsNullOrWhiteSpace(EditSubnetCidr))
            return;

        if (!IsValidCidr(EditSubnetCidr))
        {
            ErrorMessage = "فرمت CIDR نامعتبر است.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var subnetRepo = scope.ServiceProvider.GetRequiredService<ISubnetRepository>();

            SelectedSubnet.SubnetCidr = EditSubnetCidr.Trim();
            await subnetRepo.UpdateAsync(SelectedSubnet);
            await LoadSubnetsAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"خطا در به‌روزرسانی: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool CanUpdateSubnet() => SelectedSubnet != null && !string.IsNullOrWhiteSpace(EditSubnetCidr);

    [RelayCommand(CanExecute = nameof(CanDeleteSubnet))]
    private async Task DeleteSubnetAsync()
    {
        if (SelectedSubnet == null)
            return;

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var subnetRepo = scope.ServiceProvider.GetRequiredService<ISubnetRepository>();
            await subnetRepo.DeleteAsync(SelectedSubnet.Id);
            SelectedSubnet = null;
            await LoadSubnetsAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"خطا در حذف: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool CanDeleteSubnet() => SelectedSubnet != null;

    [RelayCommand(CanExecute = nameof(CanToggleSubnet))]
    private async Task ToggleEnabledAsync()
    {
        if (SelectedSubnet == null)
            return;

        IsBusy = true;

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var subnetRepo = scope.ServiceProvider.GetRequiredService<ISubnetRepository>();

            SelectedSubnet.IsEnabled = !SelectedSubnet.IsEnabled;
            await subnetRepo.UpdateAsync(SelectedSubnet);
            await LoadSubnetsAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"خطا: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool CanToggleSubnet() => SelectedSubnet != null;

    private static bool IsValidCidr(string cidr) =>
        !string.IsNullOrWhiteSpace(cidr) && CidrRegex.IsMatch(cidr.Trim());
}
