namespace FluentCleaner.Services;

// [Modern] the cleaning engine lives in Core and can't see this app's settings or strings.
// this class hands them over, one line each
internal sealed class CleanerHost : ICleanerHost
{
    private static AppSettings Settings => AppSettings.Instance;   // shorthand, read fresh on every call so Settings changes apply right away

    public IEnumerable<string> GlobalExclusions    => Settings.GlobalExclusionsEnabled ? Settings.GlobalExclusions : [];   // Settings > Exclusions, empty when switched off
    public IEnumerable<string> CookieDomainsToKeep => Settings.CookieDomainsToKeep;                                         // Cookie Manager keep list

    public string DeletedFile(string path)               => ResourceService.Fmt("Prog_Deleted", path);                         // status text "deleted <file>"
    public string DeletedRegistry(string item)           => ResourceService.Fmt("Prog_Registry", item);                        // status text "deleted <registry key>"
    public string CleanedCookies(int count, string path) => ResourceService.Fmt("Cleaning_CleanedCookies", count, path);       // status text "<n> cookies removed"
}
