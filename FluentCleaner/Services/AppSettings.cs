using System.Runtime.InteropServices;
using System.Text;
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
    public static AppSettings Instance { get; private set; } = null!;

    private static readonly string PortablePath = Path.Combine(AppContext.BaseDirectory, "settings.json");
    private static readonly string RoamingPath  = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "FluentCleaner", "settings.json");

    private static string SettingsFile = ResolveSettingsPath(PortablePath, RoamingPath);

    [JsonIgnore]
    public static bool IsPortable => SettingsFile == PortablePath;

    [JsonIgnore]
    public static string ActiveSettingsPath => SettingsFile;

    public static string ResolveSettingsPath(string portablePath, string roamingPath) =>
        File.Exists(portablePath) ? portablePath : roamingPath;

    static AppSettings() => Instance = Load();

    // --- persisted settings -----------------------------------------------

    public string? CustomWinapp2Path { get; set; }
    public string? Theme             { get; set; }
    public HashSet<string> SelectedEntries { get; set; } = [];

    // Keeps an intentional empty selection distinct from first-run defaults.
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

    // Window material, chosen in Settings: "mica" (default), "micaalt" or "acrylic".
    public string Backdrop { get; set; } = "micaalt";

    // remembered window size; restored on next launch
    public int WindowWidth  { get; set; } = 1160;
    public int WindowHeight { get; set; } = 740;

    // remembered cleaner left pane width; resizable via mouse drag
    public double CleanerPaneWidth { get; set; } = 360;

    // remembered hero summary expanded state on CleanerPage
    public bool CleanerHeroExpanded { get; set; } = true;

    // remembered navigation rail pin state (false = 48px icon rail, true = pinned 232px inline)
    public bool IsNavPanePinned { get; set; } = false;

    // Junk growth tracker; logged after every successful clean run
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

    // true once the user dismisses the startup donation tip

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

    [JsonIgnore]
    public bool HasCustomPath =>
        !string.IsNullOrWhiteSpace(CustomWinapp2Path) && File.Exists(CustomWinapp2Path);

    public static void Reload() => Instance = Load();

    public IEnumerable<string> ResolveDatabasePaths()
    {
        if (EnableWinapp2)
        {
            var p = AppPaths.Resolve("Winapp2.ini");
            if (File.Exists(p)) yield return p;

            var sysRules = Path.Combine(AppContext.BaseDirectory, "WindowsSystemRules.ini");
            if (File.Exists(sysRules)) yield return sysRules;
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

    public string ResolveWinapp2Path()
    {
        if (!string.IsNullOrWhiteSpace(CustomWinapp2Path) && File.Exists(CustomWinapp2Path))
            return CustomWinapp2Path;
        return AppPaths.Resolve("Winapp2.ini");
    }

    public void Save() => SaveTo(SettingsFile);

    public void SaveTo(string path)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            var copy = CloneWithTransformedKeys(this, ProtectSecret);
            File.WriteAllText(path, JsonSerializer.Serialize(copy, SettingsJson.Default.AppSettings));
        }
        catch { }
    }

    private static AppSettings Load() => LoadFrom(SettingsFile);

    public static AppSettings LoadFrom(string path)
    {
        try
        {
            if (!File.Exists(path)) return new();
            var s = JsonSerializer.Deserialize(File.ReadAllText(path), SettingsJson.Default.AppSettings) ?? new();
            s.CustomWinapp2Path = NormalizePath(s.CustomWinapp2Path);
            s.GroqApiKey = UnprotectSecret(s.GroqApiKey);
            s.OpenAiApiKey = UnprotectSecret(s.OpenAiApiKey);
            s.AnthropicApiKey = UnprotectSecret(s.AnthropicApiKey);
            return s;
        }
        catch { return new(); }
    }

    public static bool SetPortableMode(bool enable, out string? error)
        => SwitchStorageLocation(Instance, enable, PortablePath, RoamingPath, ref SettingsFile, out error);

    public static bool SwitchStorageLocation(
        AppSettings instance,
        bool enablePortable,
        string portablePath,
        string roamingPath,
        ref string activeFile,
        out string? error)
    {
        error = null;
        string target = enablePortable ? portablePath : roamingPath;
        try
        {
            var dir = Path.GetDirectoryName(target);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(target, JsonSerializer.Serialize(instance, SettingsJson.Default.AppSettings));
            if (!enablePortable && File.Exists(portablePath))
                File.Delete(portablePath);
            activeFile = target;
            return true;
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
        {
            error = ex.Message;
            return false;
        }
    }

    public static void ExportTo(string path) => ExportTo(Instance, path);

    public static void ExportTo(AppSettings source, string path)
    {
        var sanitized = CloneWithTransformedKeys(source, _ => null);
        sanitized.PostCleanEnabled = false;
        sanitized.PostCleanCommands = "";
        File.WriteAllText(path, JsonSerializer.Serialize(sanitized, SettingsJson.Default.AppSettings));
    }

    public static void ImportFrom(string path)
    {
        Instance = ParseImportedFile(path);
        Instance.Save();
    }

    public static AppSettings ParseImportedFile(string path)
    {
        var json = File.ReadAllText(path);
        var s = JsonSerializer.Deserialize(json, SettingsJson.Default.AppSettings) ?? new();
        s.CustomWinapp2Path = NormalizePath(s.CustomWinapp2Path);
        // Never silently import arbitrary cmd.exe /c post-clean commands from external JSON files.
        s.PostCleanEnabled = false;
        s.PostCleanCommands = "";
        s.GroqApiKey = UnprotectSecret(s.GroqApiKey);
        s.OpenAiApiKey = UnprotectSecret(s.OpenAiApiKey);
        s.AnthropicApiKey = UnprotectSecret(s.AnthropicApiKey);
        return s;
    }

    private static AppSettings CloneWithTransformedKeys(AppSettings src, Func<string?, string?> transformKey)
    {
        var json = JsonSerializer.Serialize(src, SettingsJson.Default.AppSettings);
        var clone = JsonSerializer.Deserialize(json, SettingsJson.Default.AppSettings) ?? new();
        clone.GroqApiKey = transformKey(src.GroqApiKey);
        clone.OpenAiApiKey = transformKey(src.OpenAiApiKey);
        clone.AnthropicApiKey = transformKey(src.AnthropicApiKey);
        return clone;
    }

    private const string DpapiPrefix = "dpapi:";

    private static string? ProtectSecret(string? plain)
    {
        if (string.IsNullOrWhiteSpace(plain)) return plain;
        if (plain.StartsWith(DpapiPrefix, StringComparison.Ordinal)) return plain;
        try
        {
            var bytes = Encoding.UTF8.GetBytes(plain);
            var protectedBytes = DpapiProtect(bytes, protect: true);
            return protectedBytes is null ? plain : DpapiPrefix + Convert.ToBase64String(protectedBytes);
        }
        catch { return plain; }
    }

    private static string? UnprotectSecret(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || !value.StartsWith(DpapiPrefix, StringComparison.Ordinal))
            return value;
        try
        {
            var cipher = Convert.FromBase64String(value[DpapiPrefix.Length..]);
            var plainBytes = DpapiProtect(cipher, protect: false);
            return plainBytes is null ? null : Encoding.UTF8.GetString(plainBytes);
        }
        catch { return null; }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct DataBlob
    {
        public int cbData;
        public IntPtr pbData;
    }

    [DllImport("crypt32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool CryptProtectData(
        ref DataBlob pDataIn, string? szDataDescr, IntPtr pOptionalEntropy,
        IntPtr pvReserved, IntPtr pPromptStruct, int dwFlags, out DataBlob pDataOut);

    [DllImport("crypt32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool CryptUnprotectData(
        ref DataBlob pDataIn, IntPtr ppszDataDescr, IntPtr pOptionalEntropy,
        IntPtr pvReserved, IntPtr pPromptStruct, int dwFlags, out DataBlob pDataOut);

    [DllImport("kernel32.dll")]
    private static extern IntPtr LocalFree(IntPtr hMem);

    private static byte[]? DpapiProtect(byte[] input, bool protect)
    {
        if (input.Length == 0) return input;
        var inHandle = GCHandle.Alloc(input, GCHandleType.Pinned);
        var inBlob = new DataBlob { cbData = input.Length, pbData = inHandle.AddrOfPinnedObject() };
        var outBlob = new DataBlob();
        try
        {
            const int CRYPTPROTECT_UI_FORBIDDEN = 0x1;
            bool ok = protect
                ? CryptProtectData(ref inBlob, null, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, CRYPTPROTECT_UI_FORBIDDEN, out outBlob)
                : CryptUnprotectData(ref inBlob, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, CRYPTPROTECT_UI_FORBIDDEN, out outBlob);
            if (!ok || outBlob.pbData == IntPtr.Zero || outBlob.cbData <= 0)
                return null;
            var result = new byte[outBlob.cbData];
            Marshal.Copy(outBlob.pbData, result, 0, outBlob.cbData);
            return result;
        }
        finally
        {
            inHandle.Free();
            if (outBlob.pbData != IntPtr.Zero) LocalFree(outBlob.pbData);
        }
    }

    private static string? NormalizePath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;
        var result = Environment.ExpandEnvironmentVariables(path.Trim().Trim('"'));
        return string.IsNullOrWhiteSpace(result) ? null : result;
    }
}
