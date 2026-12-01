namespace FluentCleaner.Models;

/* Represents one application entry parsed from Winapp2.ini.
   Holds everything needed to detect whether the app is installed
   and to describe what files and registry keys should be cleaned. */

public class CleanerEntry
{
    public string Name { get; set; } = "";                          // Display name shown in the UI (e.g. "Microsoft Edge").
    public string? Section { get; set; }                            // Optional free-form section name from the ini.
    public int? LangSecRef { get; set; }                            // Category code (e.g. 3025 = Windows) used by CategoryResolver.
    public List<string> DetectKeys { get; set; } = new();          // Registry paths checked to detect installation (OR logic).
    public List<string> DetectFiles { get; set; } = new();         // File/folder paths checked to detect installation (OR logic).
    public string? SpecialDetect { get; set; }                     // Named code for well-known apps (e.g. "DET_CHROME", "DET_EDGE").
    public List<FileKeyEntry> FileKeys { get; set; } = new();      // Files to delete; path pattern, file filter, and recurse flag.
    public List<RegKeyEntry> RegKeys { get; set; } = new();        // Registry keys or values to delete.
    public List<ExcludeKeyEntry> ExcludeKeys { get; set; } = new(); // Paths/files to skip even if they match a FileKey.
    public string? Warning { get; set; }                           // Winapp2 warning shown as tooltip (e.g. "Removes saved passwords").
    public bool Default { get; set; } = true;                      // Whether this entry is checked by default in the UI.
    public string? RunningProcess { get; set; }                    // Process name(s) associated with this entry (e.g. "chrome.exe", "Code.exe").
    public string? VolumeCache { get; set; }                       // Winsys.ini only: Windows Disk Cleanup handler that does the work (e.g. "Previous Installations").

    // Not from Winapp2.ini; used internally by FluentCleaner:
    public bool IsCustom { get; set; }                             // True for entries loaded from the user's Custom/ folder.
    public bool IsCompactionOnly { get; set; }                     // True for SQLite VACUUM optimization (compacts in-place without deletion).

    public string RawText { get; set; } = "";                      // Verbatim ini block for the "Show source" view.
}
