using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluentCleaner.Services;

public record CleanHistoryEntry(DateTime Date, long BytesFreed, int ItemsRemoved);

// Reading and writing code generated at build time instead of discovered by reflection at
// run time. Required for the AOT build, which has no reflection to fall back on.
[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true, WriteIndented = true)]
[JsonSerializable(typeof(AppSettings))]
internal partial class SettingsJson : JsonSerializerContext;

// App-wide settings, persisted as a single settings.json and exposed through the
// static Instance. The Classic app reads/writes the SAME file; keys it owns
// (WindowX/WindowY, …) land in Extra and get written back untouched, so a save
// here never strips them out of the shared file.
public class AppSettings
{
    // set in the static ctor (below), not "= Load()" here: the load path is built
    // from the fields further down, which aren't set yet at this point.
    public static AppSettings Instance { get; private set; } = null!;

    // Portable mode: if settings.json sits next to the exe, use it instead of %AppData%.
    // Drop a settings.json next to FluentCleaner.exe and the app becomes fully portable.
    private static readonly string PortablePath = Path.Combine(AppContext.BaseDirectory, "settings.json");
    private static readonly string RoamingPath  = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "FluentCleaner", "settings.json");

    private static readonly string SettingsFile = File.Exists(PortablePath) ? PortablePath : RoamingPath;

    [JsonIgnore]
    public static bool IsPortable => SettingsFile == PortablePath;

    static AppSettings() => Instance = Load();

    // --- persisted settings -----------------------------------------------

    public string? CustomWinapp2Path { get; set; }
    public string? Theme             { get; set; }
    public HashSet<string> SelectedEntries { get; set; } = [];

    // so "nothing ticked on purpose" isn't mistaken for a first start
    public bool CleanerSelectionInitialized { get; set; }

    [JsonIgnore]
    public bool HasSavedCleanerSelection =>
        CleanerSelectionInitialized || SelectedEntries.Count > 0;

    // which built-in databases to load on startup
    public bool EnableWinapp2 { get; set; } = true;
    public bool EnableWinapp3 { get; set; } = false;

    // post-clean commands;one per line; global on/off switch
    public bool   PostCleanEnabled  { get; set; } = false;
    public string PostCleanCommands { get; set; } = "";

    // Global file, folder and registry exclusions;uses the same syntax as Winapp2.ini.
    // Examples: PATH|C:\Temp, FILE|C:\Logs|*.log, REG|HKCU\Software\Example
    public bool         GlobalExclusionsEnabled { get; set; } = false;
    public List<string> GlobalExclusions        { get; set; } = [];

    // Website domains protected by the Cookie Manager during browser cleaning.
    public List<string> CookieDomainsToKeep { get; set; } = [];

    // backdrop style;terminal-only tweak, no Settings UI on purpose.
    // Window material, chosen in Settings: "mica" (default), "micaalt" or "acrylic".
    public string Backdrop { get; set; } = "mica";

    // remembered window size;restored on next launch
    public int WindowWidth  { get; set; } = 1200;   // wide enough for list + details side by side
    public int WindowHeight { get; set; } = 720;

    //Junk growth tracker;logged after every successful clean run
    public bool CleanHistoryEnabled { get; set; } = true;
    public List<CleanHistoryEntry> CleanHistory { get; set; } = [];

    // Provider used for explanations and Custom Cleaner generation.
    public string AiProvider { get; set; } = "Groq";

    // Provider keys stay separate so switching providers never overwrites another key.
    public string? GroqApiKey { get; set; }
    public string? OpenAiApiKey { get; set; }
    public string? AnthropicApiKey { get; set; }

    // Modern and Classic use separate task names and schedules.
    public string ModernSchedulerFrequency { get; set; } = "Daily";
    public string ModernSchedulerTime { get; set; } = "03:00";
    public bool ModernSchedulerShutdownAfter { get; set; }

    // Settings > General: reopen last time's tabs instead of just the cleaner. OpenTabs = their keys, in order
    public bool RestoreTabs { get; set; }
    public List<string> OpenTabs { get; set; } = [];

    // Settings > General: no Warning= or open-browser prompts before a clean. off by default, it's your logins
    public bool HideWarnings { get; set; }

    // Plugins switched off in Settings > Plugins ("Tweaks", "Apps", ...), left out of the "+" menu
    public HashSet<string> HiddenPlugins { get; set; } = [];

    // UI language override; "" = follow Windows, "en-US" / "de-DE" = forced
    public string Language { get; set; } = "";

    // Last Modern version that ran; the cleaner says "what's new" once when it changes.
    // Its own key, because Classic shares this file and has different version numbers.
    public string? ModernLastVersion { get; set; }

    // Classic writes keys this app doesn't type (WindowX/WindowY). Keep them across
    // a save instead of dropping them from the shared file.
    [JsonExtensionData]
    public Dictionary<string, JsonElement> Extra { get; set; } = [];


    // -----------------------------------------------------------------------

    // re-reads settings.json from disk and replaces the current instance;useful shit after external edits, called after the user saves changes in Settings
    public static void Reload()
    {
        var old = Instance;
        Instance = Load();
        if (old.EnableWinapp2 != Instance.EnableWinapp2 || old.EnableWinapp3 != Instance.EnableWinapp3 ||
            !string.Equals(old.CustomWinapp2Path, Instance.CustomWinapp2Path, StringComparison.OrdinalIgnoreCase))
            NotifyDatabasesChanged();
    }

    internal static int DatabaseRevision { get; private set; }
    internal static event EventHandler? DatabasesChanged;

    internal static void NotifyDatabasesChanged()
    {
        DatabaseRevision++;
        DatabasesChanged?.Invoke(null, EventArgs.Empty);
    }

    internal void SaveDatabaseSettings()
    {
        Save();
        NotifyDatabasesChanged();
    }

    // yields all active database paths in load order (built-ins first, custom last)
    public IEnumerable<string> ResolveDatabasePaths()
    {
        if (EnableWinapp2)
        {
            var p = AppPaths.Resolve("Winapp2.ini");
            if (File.Exists(p)) yield return p;
        }
        // Windows' own cleanup handlers (Windows.old, update leftovers), see Winsys.ini.
        // before Winapp3 on purpose: same name in both = first one wins, and Winapp3's version is the "Dangerous" one
        var winSys = AppPaths.Resolve("Winsys.ini");
        if (winSys is not null && File.Exists(winSys) && WinSysCleaner.IsElevated) yield return winSys;
        if (AppPaths.Resolve("Winsys2.ini") is { } winSys2 && File.Exists(winSys2)) yield return winSys2;   // optional extras, work without admin
        if (EnableWinapp3)
        {
            var p = AppPaths.Resolve("Winapp3.ini");
            if (File.Exists(p)) yield return p;
        }
        if (!string.IsNullOrWhiteSpace(CustomWinapp2Path) && File.Exists(CustomWinapp2Path))
            yield return CustomWinapp2Path;
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsFile)!);
            File.WriteAllText(SettingsFile, JsonSerializer.Serialize(this, SettingsJson.Default.AppSettings));
        }
        catch { }
    }

    private static AppSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsFile)) return new();
            var s = JsonSerializer.Deserialize(File.ReadAllText(SettingsFile), SettingsJson.Default.AppSettings) ?? new();
            s.CustomWinapp2Path = NormalizePath(s.CustomWinapp2Path);
            return s;
        }
        catch { return new(); }  // corrupted file;just start fresh
    }

    // Export current settings to a file (for backup or sharing)
    public static void ExportTo(string path)
        => File.WriteAllText(path, JsonSerializer.Serialize(Instance, SettingsJson.Default.AppSettings));

    // Import settings from a file and replace the current instance
    public static void ImportFrom(string path)
    {
        var json = File.ReadAllText(path);
        var s = JsonSerializer.Deserialize(json, SettingsJson.Default.AppSettings) ?? new();
        s.CustomWinapp2Path = NormalizePath(s.CustomWinapp2Path);
        // safeguard: someone else's file could bring commands that run after every clean.
        // they come along so you can read them, but you switch them on yourself
        s.PostCleanEnabled = false;
        Instance = s;
        Instance.SaveDatabaseSettings();
    }

    // strips quotes and expands %env% variables so paths from the JSON always work
    internal static string? NormalizePath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;
        var result = Environment.ExpandEnvironmentVariables(path.Trim().Trim('"'));
        return string.IsNullOrWhiteSpace(result) ? null : result;
    }
}
