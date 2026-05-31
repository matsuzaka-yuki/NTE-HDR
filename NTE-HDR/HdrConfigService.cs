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
    private static readonly string SysSection = "[SystemSettings]";
    private static readonly string RenderSection = "[/Script/Engine.RendererSettings]";

    private static readonly string[] SysKeys =
    [
        "r.AllowHDR=1",
        "r.HDR.EnableHDROutput=1",
        "r.HDR.Display.OutputDevice=3",
        "r.HDR.Display.ColorGamut=2",
        "r.HDR.UI.CompositeMode=1",
    ];

    private const string LutKey = "r.LUT.UpdateEveryFrame=1";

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
        RemoveManagedKeys(lines);

        int sysIdx = FindSection(lines, SysSection);
        if (sysIdx < 0)
        {
            lines.Add("");
            lines.Add(SysSection);
            sysIdx = lines.Count - 1;
        }
        int ins = sysIdx + 1;
        while (ins < lines.Count && !lines[ins].Trim().StartsWith('['))
            ins++;
        foreach (var key in SysKeys)
            lines.Insert(ins++, key);

        int renderIdx = FindSection(lines, RenderSection);
        if (renderIdx < 0)
        {
            lines.Add("");
            lines.Add(RenderSection);
            renderIdx = lines.Count - 1;
        }
        ins = renderIdx + 1;
        while (ins < lines.Count && !lines[ins].Trim().StartsWith('['))
            ins++;
        if (!lines.Any(l => l.Trim() == LutKey))
            lines.Insert(ins, LutKey);

        WriteAllLinesSafe(filePath, lines);
    }

    public static void DisableHdr(string filePath)
    {
        if (!File.Exists(filePath)) return;
        RemoveReadOnly(filePath);

        var lines = File.ReadAllLines(filePath).ToList();
        RemoveManagedKeys(lines);

        CleanEmptySection(lines, SysSection);
        CleanEmptySection(lines, RenderSection);

        WriteAllLinesSafe(filePath, lines);
    }

    private static void RemoveManagedKeys(List<string> lines)
    {
        var managed = new HashSet<string>
        {
            "r.AllowHDR",
            "r.HDR.EnableHDROutput",
            "r.HDR.Display.OutputDevice",
            "r.HDR.Display.ColorGamut",
            "r.HDR.UI.CompositeMode",
            "r.HDR.UI.Level",
            "r.HDR.Display.MaxLuminance",
            "r.HDR.Display.MidLuminance",
            "r.LUT.UpdateEveryFrame",
        };

        for (int i = lines.Count - 1; i >= 0; i--)
        {
            var t = lines[i].Trim();
            if (t.StartsWith('[')) continue;
            var eq = t.IndexOf('=');
            if (eq > 0 && managed.Contains(t[..eq]))
                lines.RemoveAt(i);
        }
    }

    private static void CleanEmptySection(List<string> lines, string section)
    {
        for (int i = 0; i < lines.Count; i++)
        {
            if (lines[i].Trim() != section) continue;
            bool hasContent = false;
            for (int j = i + 1; j < lines.Count; j++)
            {
                if (lines[j].Trim().StartsWith('[')) break;
                if (!string.IsNullOrWhiteSpace(lines[j]))
                {
                    hasContent = true;
                    break;
                }
            }
            if (!hasContent)
                lines.RemoveAt(i);
            break;
        }
    }

    private static int FindSection(List<string> lines, string section)
    {
        for (int i = 0; i < lines.Count; i++)
            if (lines[i].Trim() == section) return i;
        return -1;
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
