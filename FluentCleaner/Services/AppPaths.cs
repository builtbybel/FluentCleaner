using System.Runtime.InteropServices;

namespace FluentCleaner.Services;

// Where FluentCleaner keeps its own files (databases, Custom, plugin rules).
// ZIP from GitHub: data\ next to the exe, the exe's folder is just the program.
// Store (MSIX): the install folder is read-only, so writes go to %LocalAppData%\FluentCleaner
// and the shipped files are only the fallback.
public static class AppPaths
{
    public static readonly bool IsPackaged = DetectPackage();

    public static readonly string DataDir = IsPackaged
        ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FluentCleaner")
        : Path.Combine(AppContext.BaseDirectory, "data");

    // older ZIPs kept these next to the exe. moved once, then there's only data\
    static AppPaths()
    {
        if (IsPackaged) return;
        foreach (var name in new[] { "custom", "Winapp3.ini", "Winsys2.ini", "settings.json" })
            try
            {
                var (old, now) = (Path.Combine(AppContext.BaseDirectory, name), Writable(name));
                if (Path.Exists(old) && !Path.Exists(now)) { Directory.CreateDirectory(DataDir); Directory.Move(old, now); }
            }
            catch { }
    }

    // what restart, "run as admin" and the scheduler start. Store: the app alias from the manifest;
    // the real exe sits in a versioned folder that's gone after the next update
    public static string? ExePath => IsPackaged
        ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                       "Microsoft", "WindowsApps", "fluentcleaner.exe")
        : Environment.ProcessPath;

    // where a file gets written
    public static string Writable(string relative) => Path.Combine(DataDir, relative);

    // where a file gets read: own copy first, then the one that shipped. ZIP: it ships in data\, so that's the one
    public static string Resolve(string relative)
    {
        var own = Writable(relative);
        return File.Exists(own) ? own : Path.Combine(AppContext.BaseDirectory, relative);
    }

    // shipped folder first, own folder last, so own files win when both have the same name
    public static IEnumerable<string> Dirs(string relative)
    {
        yield return Path.Combine(AppContext.BaseDirectory, relative);
        yield return Writable(relative);
    }

    // not packaged = APPMODEL_ERROR_NO_PACKAGE (15700), packaged = buffer too small (122)
    private static bool DetectPackage()
    {
        try
        {
            uint length = 0;
            return GetCurrentPackageFullName(ref length, IntPtr.Zero) != 15700;
        }
        catch { return false; }
    }

    [DllImport("kernel32.dll")]
    private static extern int GetCurrentPackageFullName(ref uint length, IntPtr name);
}
