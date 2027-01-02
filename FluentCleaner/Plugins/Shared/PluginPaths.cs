using FluentCleaner.Services;

namespace FluentCleaner.Plugins;

/// <summary>
/// Plugin data at runtime: <c>data\plugins\&lt;name&gt;\</c>, lower case like data itself.
/// Store install: an own copy in the data folder wins, the shipped one is the fallback (see AppPaths).
/// </summary>
internal static class PluginPaths
{
    private static string Relative(string plugin, string file = "") => Path.Combine("plugins", plugin.ToLowerInvariant(), file);

    // one file, own copy first
    public static string FilePath(string plugin, string file) => AppPaths.Resolve(Relative(plugin, file));

    // every folder to read, shipped first, own last
    public static IEnumerable<string> Dirs(string plugin) => AppPaths.Dirs(Relative(plugin));

    // opens Explorer with the rules file selected (footer link).
    // Store: the shipped file can't be edited, so it gets copied to the data folder first
    public static void Reveal(string plugin, string file)
    {
        var path = AppPaths.Writable(Relative(plugin, file));
        var shipped = FilePath(plugin, file);   // ZIP: same path as above, nothing to copy
        if (!File.Exists(path) && File.Exists(shipped))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.Copy(shipped, path);
        }
        System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{path}\"");
    }
}
