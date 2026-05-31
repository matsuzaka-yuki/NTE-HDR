using System.IO;
using System.Text.Json;

namespace NTEHDR;

public class AppSettings
{
    public string EngineIniPath { get; set; } = HdrConfigService.DefaultPath;
    public bool FileLock { get; set; } = true;
    public bool RenoDxEnabled { get; set; } = false;
    public string GameRootPath { get; set; } = @"E:\Neverness To Everness\Client\WindowsNoEditor\HT\Binaries\Win64";

    private static readonly string SettingsPath = Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory, "settings.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public static AppSettings Load()
    {
        if (!File.Exists(SettingsPath))
            return new AppSettings();

        try
        {
            var json = File.ReadAllText(SettingsPath);
            return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
        }
        catch
        {
            return new AppSettings();
        }
    }

    public void Save()
    {
        var json = JsonSerializer.Serialize(this, JsonOptions);
        File.WriteAllText(SettingsPath, json);
    }
}
