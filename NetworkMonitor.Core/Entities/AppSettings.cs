namespace NetworkMonitor.Core.Entities;

public class AppSettings
{
    public int Id { get; set; } = 1; // تک رکورد (Singleton row)

    public int ScanIntervalSeconds { get; set; } = 300; // پیش‌فرض ۵ دقیقه
    public string SubnetRange { get; set; } = "192.168.1.0/24";
    public bool EnableAdSync { get; set; } = true;
    public int AdSyncIntervalMinutes { get; set; } = 60;

    public bool EnableEmailAlerts { get; set; }
    public string? SmtpHost { get; set; }
    public int SmtpPort { get; set; } = 587;
    public string? SmtpUsername { get; set; }
    public string? SmtpPassword { get; set; }  // ← این رو اضافه کنید
    public string? AlertRecipientEmail { get; set; }

    public bool EnableTelegramAlerts { get; set; }
    public string? TelegramBotToken { get; set; }
    public string? TelegramChatId { get; set; }
}
