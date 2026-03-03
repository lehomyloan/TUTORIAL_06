using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly TradingConfig _config;
    private FileSystemWatcher? _watcher;

    private static readonly ConcurrentDictionary<string, bool> _processingFiles = new();

    public Worker(ILogger<Worker> logger)
    {
        _logger = logger;
        _config = TradingConfig.Load();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Service STARTED at {time}", DateTimeOffset.Now);

        SetupWatcher();

        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Heartbeat at {time}", DateTimeOffset.Now);
            await Task.Delay(TimeSpan.FromSeconds(_config.IntervalSeconds), stoppingToken);
        }
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Service STOPPED at {time}", DateTimeOffset.Now);
        _watcher?.Dispose();
        return base.StopAsync(cancellationToken);
    }

    private void SetupWatcher()
    {
        _watcher = new FileSystemWatcher(_config.InputFolder, "*.json");
        _watcher.Created += (s, e) => Task.Run(() => ProcessFile(e.FullPath));
        _watcher.EnableRaisingEvents = true;
    }

    private async Task ProcessFile(string filePath)
    {
        if (!_processingFiles.TryAdd(filePath, true))
            return;

        try
        {
            await WaitForFileReady(filePath);

            string content = await File.ReadAllTextAsync(filePath);

            await Task.Delay(2000); // simulate processing

            string destination = Path.Combine(
                _config.ProcessedFolder,
                Path.GetFileName(filePath));

            File.Move(filePath, destination, true);

            _logger.LogInformation("Processed: {file}", destination);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing file");
        }
        finally
        {
            _processingFiles.TryRemove(filePath, out _);
        }
    }

    private async Task WaitForFileReady(string path)
    {
        while (true)
        {
            try
            {
                using var stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None);
                break;
            }
            catch
            {
                await Task.Delay(500);
            }
        }
    }
}