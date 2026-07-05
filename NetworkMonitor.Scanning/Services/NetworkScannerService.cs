using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using NetworkMonitor.Core.Entities;
using NetworkMonitor.Core.Enums;
using NetworkMonitor.Core.Interfaces;
using NetworkMonitor.Data.Repositories;

namespace NetworkMonitor.Scanning.Services;

public class NetworkScannerService : INetworkScannerService
{
    private readonly ILogger<NetworkScannerService> _logger;
    private readonly ISubnetRepository _subnetRepository;
    private readonly IDeviceRepository _deviceRepository;
    private readonly IChangeLogRepository _changeLogRepository;

    // پورت‌های رایج برای اسکن
    private static readonly int[] CommonPorts = { 22, 80, 135, 139, 443, 445, 3389, 5900, 8080 };

    // تعداد همزمانی برای Ping
    private const int MaxConcurrentPings = 50;

    public NetworkScannerService(
        ILogger<NetworkScannerService> logger,
        ISubnetRepository subnetRepository,
        IDeviceRepository deviceRepository,
        IChangeLogRepository changeLogRepository)
    {
        _logger = logger;
        _subnetRepository = subnetRepository;
        _deviceRepository = deviceRepository;
        _changeLogRepository = changeLogRepository;
    }

    public async Task ScanAllSubnetsAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("شروع اسکن تمام Subnet‌های فعال...");

        var subnets = await _subnetRepository.GetEnabledSubnetsAsync();

        if (subnets.Count == 0)
        {
            _logger.LogWarning("هیچ Subnet فعالی برای اسکن یافت نشد.");
            return;
        }

        foreach (var subnet in subnets)
        {
            if (cancellationToken.IsCancellationRequested)
                break;

            _logger.LogInformation("اسکن Subnet: {Subnet}", subnet.SubnetCidr);

            try
            {
                await ScanSubnetAsync(subnet.SubnetCidr, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطا در اسکن Subnet {Subnet}", subnet.SubnetCidr);
            }
        }

        _logger.LogInformation("اسکن تمام Subnet‌ها تکمیل شد.");
    }

    public async Task<List<Device>> ScanSubnetAsync(string subnetCidr, CancellationToken cancellationToken = default)
    {
        var discoveredDevices = new List<Device>();

        var ipAddresses = GetIpAddressesFromCidr(subnetCidr);
        _logger.LogInformation("تعداد {Count} IP برای اسکن در Subnet {Subnet}", ipAddresses.Count, subnetCidr);

        // مرحله ۱: Ping Sweep (موازی)
        var onlineIps = await PingSweepAsync(ipAddresses, cancellationToken);
        _logger.LogInformation("{Count} دستگاه Online یافت شد.", onlineIps.Count);

        // مرحله ۲: جمع‌آوری اطلاعات تکمیلی برای هر IP
        foreach (var ip in onlineIps)
        {
            if (cancellationToken.IsCancellationRequested)
                break;

            try
            {
                var device = await GatherDeviceInfoAsync(ip, cancellationToken);
                discoveredDevices.Add(device);

                // ذخیره یا به‌روزرسانی در دیتابیس
                await SaveOrUpdateDeviceAsync(device);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطا در جمع‌آوری اطلاعات IP: {IP}", ip);
            }
        }

        // مرحله ۳: علامت‌گذاری دستگاه‌های Offline
        await MarkOfflineDevicesAsync(onlineIps);

        return discoveredDevices;
    }

    /// <summary>
    /// تبدیل CIDR به لیست IP (مثال: 192.168.1.0/24 → 192.168.1.1 تا 192.168.1.254)
    /// </summary>
    private List<string> GetIpAddressesFromCidr(string cidr)
    {
        var parts = cidr.Split('/');
        var baseIp = IPAddress.Parse(parts[0]);
        var prefixLength = int.Parse(parts[1]);

        var ipBytes = baseIp.GetAddressBytes();
        var hostBits = 32 - prefixLength;
        var hostCount = (1 << hostBits) - 2; // حذف Network و Broadcast

        var ips = new List<string>();

        for (int i = 1; i <= hostCount; i++)
        {
            var currentBytes = (byte[])ipBytes.Clone();
            var increment = i;

            for (int j = 3; j >= 0; j--)
            {
                currentBytes[j] += (byte)(increment & 0xFF);
                increment >>= 8;
            }

            ips.Add(new IPAddress(currentBytes).ToString());
        }

        return ips;
    }

    /// <summary>
    /// Ping موازی با محدودیت همزمانی
    /// </summary>
    private async Task<List<string>> PingSweepAsync(List<string> ipAddresses, CancellationToken cancellationToken)
    {
        var onlineIps = new List<string>();
        var semaphore = new SemaphoreSlim(MaxConcurrentPings);

        var tasks = ipAddresses.Select(async ip =>
        {
            await semaphore.WaitAsync(cancellationToken);
            try
            {
                using var ping = new Ping();
                var reply = await ping.SendPingAsync(ip, 1000); // 1 second timeout
                if (reply.Status == IPStatus.Success)
                {
                    lock (onlineIps)
                    {
                        onlineIps.Add(ip);
                    }
                }
            }
            catch
            {
                // Ignore ping failures
            }
            finally
            {
                semaphore.Release();
            }
        });

        await Task.WhenAll(tasks);
        return onlineIps;
    }

    /// <summary>
    /// جمع‌آوری اطلاعات کامل از یک IP
    /// </summary>
    private async Task<Device> GatherDeviceInfoAsync(string ipAddress, CancellationToken cancellationToken)
    {
        var device = new Device
        {
            IpAddress = ipAddress,
            Status = DeviceStatus.Online,
            LastSeenUtc = DateTime.UtcNow
        };

        // Hostname (Reverse DNS)
        try
        {
            var hostEntry = await Dns.GetHostEntryAsync(ipAddress);
            device.Hostname = hostEntry.HostName;
        }
        catch
        {
            device.Hostname = "Unknown";
        }

        // MAC Address (از ARP Table یا خود دستگاه)
        device.MacAddress = GetMacAddressFromArp(ipAddress);

        // Latency
        device.LatencyMs = await MeasureLatencyAsync(ipAddress);

        // Port Scan
        var openPorts = await ScanPortsAsync(ipAddress, cancellationToken);
        device.OpenPorts = openPorts.Select(port => new DeviceOpenPort
        {
            PortNumber = port,
            ServiceName = GetServiceName(port),
            DetectedAtUtc = DateTime.UtcNow
        }).ToList();

        // تشخیص نوع دستگاه بر اساس پورت‌های باز
        device.Type = DetectDeviceType(openPorts);

        return device;
    }

    /// <summary>
    /// اندازه‌گیری Latency با Ping
    /// </summary>
    private async Task<int?> MeasureLatencyAsync(string ipAddress)
    {
        try
        {
            using var ping = new Ping();
            var reply = await ping.SendPingAsync(ipAddress, 1000);
            return reply.Status == IPStatus.Success ? (int)reply.RoundtripTime : null;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// اسکن پورت‌های رایج
    /// </summary>
    private async Task<List<int>> ScanPortsAsync(string ipAddress, CancellationToken cancellationToken)
    {
        var openPorts = new List<int>();

        foreach (var port in CommonPorts)
        {
            if (cancellationToken.IsCancellationRequested)
                break;

            if (await IsPortOpenAsync(ipAddress, port))
            {
                openPorts.Add(port);
            }
        }

        return openPorts;
    }

    /// <summary>
    /// بررسی باز بودن یک پورت
    /// </summary>
    private async Task<bool> IsPortOpenAsync(string ipAddress, int port)
    {
        try
        {
            using var client = new TcpClient();
            var connectTask = client.ConnectAsync(ipAddress, port);
            var timeoutTask = Task.Delay(500); // 500ms timeout

            var completedTask = await Task.WhenAny(connectTask, timeoutTask);

            return completedTask == connectTask && client.Connected;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// گرفتن MAC Address از جدول ARP
    /// </summary>
    private string GetMacAddressFromArp(string ipAddress)
    {
        try
        {
            var proc = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = "arp",
                Arguments = $"-a {ipAddress}",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            });

            var output = proc?.StandardOutput.ReadToEnd();
            proc?.WaitForExit();

            if (string.IsNullOrEmpty(output))
                return "Unknown";

            // پارس خروجی arp -a
            var lines = output.Split('\n');
            foreach (var line in lines)
            {
                if (line.Contains(ipAddress))
                {
                    var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 2)
                        return parts[1].ToUpper();
                }
            }
        }
        catch
        {
            // Ignore
        }

        return "Unknown";
    }

    /// <summary>
    /// تشخیص نوع دستگاه بر اساس پورت‌های باز
    /// </summary>
    private DeviceType DetectDeviceType(List<int> openPorts)
    {
        if (openPorts.Contains(3389)) return DeviceType.Workstation; // RDP
        if (openPorts.Contains(22)) return DeviceType.Server; // SSH
        if (openPorts.Contains(80) || openPorts.Contains(443)) return DeviceType.Server;
        if (openPorts.Contains(445)) return DeviceType.Workstation; // SMB
        return DeviceType.Unknown;
    }

    /// <summary>
    /// نام سرویس بر اساس شماره پورت
    /// </summary>
    private string GetServiceName(int port)
    {
        return port switch
        {
            22 => "SSH",
            80 => "HTTP",
            135 => "RPC",
            139 => "NetBIOS",
            443 => "HTTPS",
            445 => "SMB",
            3389 => "RDP",
            5900 => "VNC",
            8080 => "HTTP-ALT",
            _ => "Unknown"
        };
    }

    /// <summary>
    /// ذخیره یا به‌روزرسانی Device در دیتابیس
    /// </summary>
    private async Task SaveOrUpdateDeviceAsync(Device device)
    {
        var existing = await _deviceRepository.GetByIpAsync(device.IpAddress);

        if (existing == null)
        {
            // دستگاه جدید
            device.FirstSeenUtc = DateTime.UtcNow;
            device.Status = DeviceStatus.NewlyDiscovered;
            await _deviceRepository.AddAsync(device);

            // ثبت ChangeLog
            await _changeLogRepository.AddAsync(new DeviceChangeLog
            {
                DeviceId = device.Id,
                Type = ChangeType.NewDeviceDiscovered,
                OccurredAtUtc = DateTime.UtcNow
            });

            _logger.LogInformation("دستگاه جدید کشف شد: {IP} - {Hostname}", device.IpAddress, device.Hostname);
        }
        else
        {
            // به‌روزرسانی دستگاه موجود
            existing.LastSeenUtc = DateTime.UtcNow;
            existing.Hostname = device.Hostname;
            existing.MacAddress = device.MacAddress;
            existing.LatencyMs = device.LatencyMs;
            existing.Type = device.Type;

            if (existing.Status == DeviceStatus.Offline)
            {
                existing.Status = DeviceStatus.Online;
                await _changeLogRepository.AddAsync(new DeviceChangeLog
                {
                    DeviceId = existing.Id,
                    Type = ChangeType.DeviceCameOnline,
                    OccurredAtUtc = DateTime.UtcNow
                });
            }

            await _deviceRepository.UpdateAsync(existing);
        }
    }

    /// <summary>
    /// علامت‌گذاری دستگاه‌های Offline
    /// </summary>
    private async Task MarkOfflineDevicesAsync(List<string> onlineIps)
    {
        var allDevices = await _deviceRepository.GetAllAsync();

        foreach (var device in allDevices.Where(d => d.Status == DeviceStatus.Online))
        {
            if (!onlineIps.Contains(device.IpAddress))
            {
                device.Status = DeviceStatus.Offline;
                device.LastOfflineUtc = DateTime.UtcNow;
                await _deviceRepository.UpdateAsync(device);

                await _changeLogRepository.AddAsync(new DeviceChangeLog
                {
                    DeviceId = device.Id,
                    Type = ChangeType.DeviceWentOffline,
                    OccurredAtUtc = DateTime.UtcNow
                });

                _logger.LogWarning("دستگاه Offline شد: {IP} - {Hostname}", device.IpAddress, device.Hostname);
            }
        }
    }
}
