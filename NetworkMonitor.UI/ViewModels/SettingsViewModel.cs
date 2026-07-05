using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using NetworkMonitor.Core.Entities;
using NetworkMonitor.Data.Repositories;

namespace NetworkMonitor.UI.ViewModels;

public partial class SettingsViewModel : ViewModelBase
{
    private readonly IServiceScopeFactory _scopeFactory;
    private AppSettings? _settings;

    [ObservableProperty]
    private int _scanIntervalSeconds = 300;

    [ObservableProperty]
    private string _subnetRange = "192.168.1.0/24";

    [ObservableProperty]
    private bool _enableAdSync = true;

    [ObservableProperty]
    private int _adSyncIntervalMinutes = 60;

    [ObservableProperty]
    private bool _enableEmailAlerts;

    [ObservableProperty]
    private string? _smtpHost;

    [ObservableProperty]
    private int _smtpPort = 587;

    [ObservableProperty]
    private string? _smtpUsername;

    [ObservableProperty]
    private string? _smtpPassword;

    [ObservableProperty]
    private string? _alertRecipientEmail;

    [ObservableProperty]
    private bool _enableTelegramAlerts;

    [ObservableProperty]
    private string? _telegramBotToken;

    [ObservableProperty]
    private string? _telegramChatId;

    [ObservableProperty]
    private string? _saveSuccessMessage;

    public SettingsViewModel(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public override async Task OnNavigatedToAsync()
    {
        IsBusy = true;
        ErrorMessage = null;
        SaveSuccessMessage = null;

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var settingsRepo = scope.ServiceProvider.GetRequiredService<ISettingsRepository>();
            _settings = await settingsRepo.GetAsync();

            ScanIntervalSeconds = _settings.ScanIntervalSeconds;
            SubnetRange = _settings.SubnetRange;
            EnableAdSync = _settings.EnableAdSync;
            AdSyncIntervalMinutes = _settings.AdSyncIntervalMinutes;
            EnableEmailAlerts = _settings.EnableEmailAlerts;
            SmtpHost = _settings.SmtpHost;
            SmtpPort = _settings.SmtpPort;
            SmtpUsername = _settings.SmtpUsername;
            SmtpPassword = _settings.SmtpPassword;
            AlertRecipientEmail = _settings.AlertRecipientEmail;
            EnableTelegramAlerts = _settings.EnableTelegramAlerts;
            TelegramBotToken = _settings.TelegramBotToken;
            TelegramChatId = _settings.TelegramChatId;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"خطا در بارگذاری تنظیمات: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SaveSettingsAsync()
    {
        if (_settings == null)
            return;

        IsBusy = true;
        ErrorMessage = null;
        SaveSuccessMessage = null;

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var settingsRepo = scope.ServiceProvider.GetRequiredService<ISettingsRepository>();

            _settings.ScanIntervalSeconds = ScanIntervalSeconds;
            _settings.SubnetRange = SubnetRange;
            _settings.EnableAdSync = EnableAdSync;
            _settings.AdSyncIntervalMinutes = AdSyncIntervalMinutes;
            _settings.EnableEmailAlerts = EnableEmailAlerts;
            _settings.SmtpHost = SmtpHost;
            _settings.SmtpPort = SmtpPort;
            _settings.SmtpUsername = SmtpUsername;
            if (!string.IsNullOrEmpty(SmtpPassword))
                _settings.SmtpPassword = SmtpPassword;
            _settings.AlertRecipientEmail = AlertRecipientEmail;
            _settings.EnableTelegramAlerts = EnableTelegramAlerts;
            _settings.TelegramBotToken = TelegramBotToken;
            _settings.TelegramChatId = TelegramChatId;

            await settingsRepo.UpdateAsync(_settings);
            SaveSuccessMessage = "تنظیمات با موفقیت ذخیره شد.";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"خطا در ذخیره تنظیمات: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
