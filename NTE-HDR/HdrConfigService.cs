using System.IO;
using System.Text;

namespace NTEHDR;

public class HdrConfig
{
    public bool EnableHDR { get; set; } = true;
    public double UILevel { get; set; } = 1.0;
    public double MaxLuminance { get; set; } = 1000;
    public double MidLuminance { get; set; } = 18;
}

public static class HdrConfigService
{
    private static readonly string Header = "[/Script/Engine.RendererSettings]";

    public static string DefaultPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "HT", "Saved", "Config", "Windows", "Engine.ini");

    public static bool IsHdrEnabled(string filePath)
    {
        if (!File.Exists(filePath)) return false;
        var content = File.ReadAllText(filePath);
        return content.Contains("r.HDR.EnableHDROutput=1");
    }

    public static void EnableHdr(string filePath, HdrConfig config)
    {
        EnsureFileExists(filePath);
        RemoveReadOnly(filePath);

        var lines = File.ReadAllLines(filePath).ToList();
        RemoveHdrSection(lines);

        int insertIndex = lines.Count;
        for (int i = 0; i < lines.Count; i++)
        {
            if (lines[i].Trim() == Header)
            {
                insertIndex = i + 1;
                break;
            }
        }

        bool hasSection = lines.Any(l => l.Trim() == Header);
        if (!hasSection)
        {
            lines.Add(Header);
            insertIndex = lines.Count;
        }

        var hdrEntries = new List<string>
        {
            $"r.HDR.EnableHDROutput=1",
            $"r.HDR.UI.Level={config.UILevel:F1}",
            $"r.HDR.Display.MaxLuminance={config.MaxLuminance:F0}",
            $"r.HDR.Display.MidLuminance={config.MidLuminance:F0}",
        };

        lines.InsertRange(insertIndex, hdrEntries);
        WriteAllLinesSafe(filePath, lines);
    }

    public static void DisableHdr(string filePath)
    {
        if (!File.Exists(filePath)) return;
        RemoveReadOnly(filePath);

        var lines = File.ReadAllLines(filePath).ToList();
        RemoveHdrSection(lines);

        if (lines.Count > 0 && lines[lines.Count - 1].Trim() == Header)
            lines.RemoveAt(lines.Count - 1);

        for (int i = lines.Count - 1; i >= 0; i--)
        {
            if (lines[i].Trim() == Header)
            {
                bool hasContentAfter = false;
                for (int j = i + 1; j < lines.Count; j++)
                {
                    if (!string.IsNullOrWhiteSpace(lines[j]))
                    {
                        hasContentAfter = true;
                        break;
                    }
                }
                if (!hasContentAfter)
                    lines.RemoveAt(i);
                break;
            }
        }

        WriteAllLinesSafe(filePath, lines);
    }

    public static HdrConfig ReadCurrentConfig(string filePath)
    {
        var config = new HdrConfig();
        if (!File.Exists(filePath)) return config;

        var content = File.ReadAllText(filePath);
        config.EnableHDR = content.Contains("r.HDR.EnableHDROutput=1");

        config.UILevel = ParseDouble(content, "r.HDR.UI.Level=", 1.0);
        config.MaxLuminance = ParseDouble(content, "r.HDR.Display.MaxLuminance=", 1000);
        config.MidLuminance = ParseDouble(content, "r.HDR.Display.MidLuminance=", 18);

        return config;
    }

    private static double ParseDouble(string content, string key, double defaultVal)
    {
        var idx = content.IndexOf(key);
        if (idx < 0) return defaultVal;
        var start = idx + key.Length;
        var end = start;
        while (end < content.Length && content[end] != '\r' && content[end] != '\n')
            end++;
        return double.TryParse(content.Substring(start, end - start), out var val) ? val : defaultVal;
    }

    private static void RemoveHdrSection(List<string> lines)
    {
        for (int i = lines.Count - 1; i >= 0; i--)
        {
            if (lines[i].TrimStart().StartsWith("r.HDR."))
                lines.RemoveAt(i);
        }
    }

    public static void SetReadOnly(string filePath)
    {
        if (!File.Exists(filePath)) return;
        var attrs = File.GetAttributes(filePath);
        File.SetAttributes(filePath, attrs | FileAttributes.ReadOnly);
    }

    public static void ClearReadOnly(string filePath)
    {
        if (!File.Exists(filePath)) return;
        var attrs = File.GetAttributes(filePath);
        if ((attrs & FileAttributes.ReadOnly) != 0)
            File.SetAttributes(filePath, attrs & ~FileAttributes.ReadOnly);
    }

    public static bool IsReadOnly(string filePath)
    {
        if (!File.Exists(filePath)) return false;
        return (File.GetAttributes(filePath) & FileAttributes.ReadOnly) != 0;
    }

    private static void RemoveReadOnly(string filePath)
    {
        if (!File.Exists(filePath)) return;
        var attrs = File.GetAttributes(filePath);
        if ((attrs & FileAttributes.ReadOnly) != 0)
            File.SetAttributes(filePath, attrs & ~FileAttributes.ReadOnly);
    }

    private static void EnsureFileExists(string filePath)
    {
        var dir = Path.GetDirectoryName(filePath);
        if (dir != null && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);
        if (!File.Exists(filePath))
            File.WriteAllText(filePath, "", Encoding.UTF8);
    }

    private static void WriteAllLinesSafe(string filePath, List<string> lines)
    {
        var tmpPath = filePath + ".ntehdr_tmp";
        File.WriteAllLines(tmpPath, lines, Encoding.UTF8);
        File.Copy(tmpPath, filePath, overwrite: true);
        File.Delete(tmpPath);
    }
}
