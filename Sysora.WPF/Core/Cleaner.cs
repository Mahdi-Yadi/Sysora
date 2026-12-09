using System.IO;

namespace Sysora.WPF.Core;

public record Target(string Name, string Dir, string Pattern);
public record Row(string Name, string Size);

public static class Cleaner
{
    static string X(string s) => Environment.ExpandEnvironmentVariables(s);

    public static readonly Target[] Targets =
    {
        new("User temp files", Path.GetTempPath(), "*"),
        new("Windows temp", X(@"%WINDIR%\Temp"), "*"),
        new("Crash dumps", X(@"%LOCALAPPDATA%\CrashDumps"), "*"),
        new("Thumbnail cache", X(@"%LOCALAPPDATA%\Microsoft\Windows\Explorer"), "thumbcache_*.db"),
        new("Windows error reports", X(@"%PROGRAMDATA%\Microsoft\Windows\WER"), "*"),
    };

    static readonly EnumerationOptions Opt = new()
    { RecurseSubdirectories = true, IgnoreInaccessible = true, AttributesToSkip = FileAttributes.ReparsePoint };

    static IEnumerable<FileInfo> Files(Target t) =>
        Directory.Exists(t.Dir) ? new DirectoryInfo(t.Dir).EnumerateFiles(t.Pattern, Opt) : Enumerable.Empty<FileInfo>();

    public static long Size(Target t)
    {
        long s = 0;
        foreach (var f in Files(t)) try { s += f.Length; } catch { }
        return s;
    }

    public static long Clean(Target t)
    {
        long freed = 0;
        foreach (var f in Files(t)) try { var l = f.Length; f.Delete(); freed += l; } catch { /* in use: skip */ }
        return freed;
    }

    public static string Fmt(long b) => b >= 1L << 30 ? $"{b / (double)(1L << 30):0.0} GB" : $"{b / (double)(1L << 20):0.0} MB";
}
