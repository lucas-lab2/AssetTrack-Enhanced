using AssetTrack.Data;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Security.Cryptography;

namespace AssetTrack.Services;
public sealed class WarrantyOutbox(IDbContextFactory<AppDb> factory, IConfiguration config)
{
    private readonly SemaphoreSlim gate = new(1, 1);
    private string Folder => Path.Combine(config["DATA_DIR"] ?? "data", "outbox");
    public int Days => Math.Clamp(config.GetValue("WARRANTY_DAYS", 30), 1, 365);
    public async Task<int> CheckAsync(CancellationToken token = default)
    {
        await gate.WaitAsync(token);
        try
        {
            Directory.CreateDirectory(Folder);
            await using var db = await factory.CreateDbContextAsync(token);
            var today = DateTime.UtcNow.Date;
            var end = today.AddDays(Days + 1);
            var devices = await db.Devices.AsNoTracking().Where(d => d.Status != DeviceStatus.Retired && d.WarrantyExpiration >= today && d.WarrantyExpiration < end).ToListAsync(token);
            int count = 0;
            foreach (var device in devices)
            {
                // Stable filename is the durable deduplication record, including across restarts.
                var key = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(device.AssetTag)));
                var path = Path.Combine(Folder, $"{key}.eml");
                if (File.Exists(path)) continue;
                var body = $"Device: {device.Name}\r\nAsset tag: {device.AssetTag}\r\nWarranty expires: {device.WarrantyExpiration:yyyy-MM-dd}\r\nReview renewal or replacement options.";
                var encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(body), Base64FormattingOptions.InsertLineBreaks);
                var message = $"From: assettrack@example.test\r\nTo: inventory@example.test\r\nSubject: Device warranty expiring\r\nDate: {DateTimeOffset.UtcNow:R}\r\nMIME-Version: 1.0\r\nContent-Type: text/plain; charset=utf-8\r\nContent-Transfer-Encoding: base64\r\n\r\n{encoded}\r\n";
                var temp = path + ".tmp";
                await File.WriteAllTextAsync(temp, message, token);
                File.Move(temp, path, false);
                count++;
            }
            return count;
        }
        finally { gate.Release(); }
    }
    public IReadOnlyList<string> List() => Directory.Exists(Folder) ? Directory.GetFiles(Folder, "*.eml").Select(Path.GetFileName).OfType<string>().OrderBy(x => x).ToList() : [];
    public async Task<string> PreviewAsync(string name)
    {
        if (!List().Contains(name)) throw new InvalidOperationException("Notification not found.");
        var message = await File.ReadAllTextAsync(Path.Combine(Folder, name));
        var split = message.IndexOf("\r\n\r\n", StringComparison.Ordinal);
        return Encoding.UTF8.GetString(Convert.FromBase64String(message[(split + 4)..]));
    }
}
public sealed class WarrantyWorker(WarrantyOutbox outbox, ILogger<WarrantyWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromDays(1));
        do
        {
            try { await outbox.CheckAsync(stoppingToken); }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { return; }
            catch (Exception ex) { logger.LogError(ex, "Warranty check failed."); }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
