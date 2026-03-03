using Microsoft.Win32;

public class TradingConfig
{
    public string InputFolder { get; set; } = "";
    public string ProcessedFolder { get; set; } = "";
    public int IntervalSeconds { get; set; } = 30;

    public static TradingConfig Load()
    {
        var config = new TradingConfig();

        try
        {
            using var key = Registry.LocalMachine.OpenSubKey(@"Software\TradingService");

            if (key == null)
                throw new Exception("Registry key not found.");

            config.InputFolder = key.GetValue("InputFolder")?.ToString() ?? "";
            config.ProcessedFolder = key.GetValue("ProcessedFolder")?.ToString() ?? "";
            config.IntervalSeconds = Convert.ToInt32(key.GetValue("IntervalSeconds") ?? 30);

            if (string.IsNullOrWhiteSpace(config.InputFolder) ||
                string.IsNullOrWhiteSpace(config.ProcessedFolder) ||
                config.IntervalSeconds <= 0)
            {
                throw new Exception("Invalid configuration.");
            }

            Directory.CreateDirectory(config.InputFolder);
            Directory.CreateDirectory(config.ProcessedFolder);
        }
        catch
        {
            // Fallback cho Mac
            config.InputFolder = "input";
            config.ProcessedFolder = "processed";
            config.IntervalSeconds = 30;

            Directory.CreateDirectory(config.InputFolder);
            Directory.CreateDirectory(config.ProcessedFolder);
        }

        return config;
    }
}