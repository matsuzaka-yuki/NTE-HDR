using System.IO;
using System.Reflection;

namespace NTEHDR;

public static class RenoDxService
{
    private static readonly string[] FileNames = ["d3d12.dll", "renodx-ue-extended.addon64"];

    public static bool IsDeployed(string gamePath)
    {
        if (string.IsNullOrEmpty(gamePath) || !Directory.Exists(gamePath))
            return false;
        return FileNames.All(f => File.Exists(Path.Combine(gamePath, f)));
    }

    public static void Deploy(string gamePath)
    {
        if (string.IsNullOrEmpty(gamePath))
            throw new InvalidOperationException("游戏目录未设置");
        if (!Directory.Exists(gamePath))
            Directory.CreateDirectory(gamePath);

        var asm = Assembly.GetExecutingAssembly();
        var allResources = asm.GetManifestResourceNames();

        foreach (var fileName in FileNames)
        {
            var resourceName = allResources.FirstOrDefault(r =>
                r.EndsWith("." + fileName, StringComparison.OrdinalIgnoreCase))
                ?? throw new FileNotFoundException($"未找到嵌入资源: {fileName}");

            using var stream = asm.GetManifestResourceStream(resourceName)
                ?? throw new FileNotFoundException($"无法读取嵌入资源: {fileName}");

            var targetPath = Path.Combine(gamePath, fileName);
            using var fs = new FileStream(targetPath, FileMode.Create, FileAccess.Write);
            stream.CopyTo(fs);
        }
    }

    public static void Undeploy(string gamePath)
    {
        if (string.IsNullOrEmpty(gamePath) || !Directory.Exists(gamePath))
            return;

        foreach (var fileName in FileNames)
        {
            var targetPath = Path.Combine(gamePath, fileName);
            if (File.Exists(targetPath))
                File.Delete(targetPath);
        }
    }
}
