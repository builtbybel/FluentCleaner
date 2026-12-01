namespace FluentCleaner.Services;

/// <summary>
/// Minimal xUnit test shim for WinUI ResourceLoader-backed ResourceService
/// so WinUI-free services (CleaningService, FileLocksmithService, CookieService) can be tested directly.
/// </summary>
public static class ResourceService
{
    public static string Get(string key) => key;
    public static string Fmt(string key, params object[] args) =>
        args.Length == 0 ? key : $"{key}:{string.Join(",", args)}";
}
