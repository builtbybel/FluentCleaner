using FluentCleaner.Models;
using FluentCleaner.Services;
using System.Collections.ObjectModel;

namespace FluentCleaner.ViewModels;

//Self-contained CLI module for winapp2 clean/analyze/scan/list/categories commands.
// CliViewModel owns one instance and forwards all cleaner-related commands here
public class CliCleanerModule
{
    private readonly Winapp2Parser    _parser    = new();
    private readonly DetectionService _detection = new();
    private readonly CleaningService  _cleaner   = new();

    private List<CleanerEntry> _entries = [];   // loaded on InitAsync, used for all commands

    // --- Init -------------------------------------------------------------------

    // Loads every enabled database, merges and deduplicates entries, filters to installed apps.
    // Returns (databaseCount, entryCount) so CliViewModel can format the startup message.
    public async Task<(int Databases, int Entries)> InitAsync()
    {
        // Old single-database terminal loading. I kept this here as reference because
        // the Cleaner page now supports with v26.04.30 multiple enabled databases.
        // var path = AppSettings.Instance.ResolveWinapp2Path();
        // var all = await _parser.ParseFileAsync(path);

        // Match the Cleaner page: load every enabled database, merge entries,
        // then deduplicate by name so Winapp2/Winapp3/custom overlaps stay sane.
        var paths = AppSettings.Instance.ResolveDatabasePaths().ToList();
        var all   = new List<CleanerEntry>();
        foreach (var path in paths)
            all.AddRange(await _parser.ParseFileAsync(path));

        all      = all.DistinctBy(e => e.Name, StringComparer.OrdinalIgnoreCase).ToList();
        _entries = await Task.Run(() => all.Where(_detection.IsInstalled).ToList());

        return (paths.Count, _entries.Count);
    }

    // --- Autocomplete -----------------------------------------------------------

    // Entry names that contain the query; used for clean/analyze/scan/list suggestions
    public IEnumerable<string> GetEntrySuggestions(string query) =>
        _entries.Select(e => e.Name)
                .Where(n => n.Contains(query, StringComparison.OrdinalIgnoreCase));

    // Category names that contain the query; used for "clean/analyze/scan category <name>"
    public IEnumerable<string> GetCategorySuggestions(string query) =>
        CategoryNames().Where(n => n.Contains(query, StringComparison.OrdinalIgnoreCase));

    // --- Command dispatch -------------------------------------------------------

    public async Task ExecuteAsync(string verb, string arg, ObservableCollection<string> output, Action<bool> setBusy)
    {
        switch (verb)
        {
            case "clean":      await RunCleanAsync(arg, output, setBusy);   break;
            case "analyze":
            case "scan":       await RunAnalyzeAsync(arg, output, setBusy); break;
            case "list":       RunList(arg, output);                        break;
            case "categories": RunCategories(output);                       break;
        }
    }

    // --- Commands ---------------------------------------------------------------

    // Scans and deletes;single entry, whole category, or everything
    private async Task RunCleanAsync(string name, ObservableCollection<string> output, Action<bool> setBusy)
    {
        var entries = ResolveEntries(name);
        if (entries.Count == 0) { output.Add(ResourceService.Fmt("CLI_NoMatch", name)); return; }

        setBusy(true);
        int totalCount = 0; long totalBytes = 0;
        var dq = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread();
        void AddLine(string line) { if (dq is not null) dq.TryEnqueue(() => output.Add(line)); else lock (output) output.Add(line); }
        using var throttle = new SemaphoreSlim(Math.Clamp(Environment.ProcessorCount, 4, 16));

        try
        {
            await Task.WhenAll(entries.Select(async entry =>
            {
                await throttle.WaitAsync();
                ScanResult result;
                (int count, long bytes) outcome = default;
                try
                {
                    result = await _cleaner.AnalyzeAsync(entry);
                    if (result.FilesToDelete.Count > 0 || result.RegistryToDelete.Count > 0)
                        outcome = await _cleaner.CleanAsync(result);
                }
                finally
                {
                    throttle.Release();
                }

                if (result.FilesToDelete.Count == 0 && result.RegistryToDelete.Count == 0) return;
                Interlocked.Add(ref totalCount, outcome.count);
                Interlocked.Add(ref totalBytes, outcome.bytes);
                AddLine(ResourceService.Fmt("CLI_CleanEntry", entry.Name, outcome.count, ScanResult.FormatBytes(outcome.bytes)));
            }));

            AddLine(totalCount > 0
                ? ResourceService.Fmt("CLI_CleanDone", totalCount, ScanResult.FormatBytes(totalBytes))
                : ResourceService.Get("CLI_NothingToClean"));
        }
        finally
        {
            setBusy(false);
        }
    }

    // Scans only, nothing gets deleted;single entry, whole category, or everything
    private async Task RunAnalyzeAsync(string name, ObservableCollection<string> output, Action<bool> setBusy)
    {
        var entries = ResolveEntries(name);
        if (entries.Count == 0) { output.Add(ResourceService.Fmt("CLI_NoMatch", name)); return; }

        setBusy(true);
        long totalBytes = 0;
        var dq = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread();
        void AddLine(string line) { if (dq is not null) dq.TryEnqueue(() => output.Add(line)); else lock (output) output.Add(line); }
        using var throttle = new SemaphoreSlim(Math.Clamp(Environment.ProcessorCount, 4, 16));

        try
        {
            await Task.WhenAll(entries.Select(async entry =>
            {
                await throttle.WaitAsync();
                ScanResult result;
                try
                {
                    result = await _cleaner.AnalyzeAsync(entry);
                }
                finally
                {
                    throttle.Release();
                }

                if (result.FilesToDelete.Count == 0 && result.RegistryToDelete.Count == 0) return;
                Interlocked.Add(ref totalBytes, result.TotalBytes);
                AddLine(ResourceService.Fmt("CLI_AnalyzeEntry", entry.Name, result.FilesToDelete.Count, result.RegistryToDelete.Count, result.FormattedSize));
            }));

            AddLine(totalBytes > 0
                ? ResourceService.Fmt("CLI_AnalyzeTotal", ScanResult.FormatBytes(totalBytes))
                : ResourceService.Get("CLI_NothingFound"));
        }
        finally
        {
            setBusy(false);
        }
    }

    // Dumps all (or filtered) entry names
    private void RunList(string filter, ObservableCollection<string> output)
    {
        var list = string.IsNullOrWhiteSpace(filter)
            ? _entries
            : _entries.Where(e => e.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();
        foreach (var e in list)
            output.Add($"  {e.Name}");
        output.Add(ResourceService.Fmt("CLI_ListEntries", list.Count));
    }

    private void RunCategories(ObservableCollection<string> output)
    {
        var cats = CategoryNames();
        foreach (var c in cats) output.Add($"  {c}");
        output.Add(ResourceService.Fmt("CLI_ListCategories", cats.Count));
    }

    // --- Helpers ----------------------------------------------------------------

    // Resolves "all", "selected", "category <name>", or a single entry name to a list of entries
    private List<CleanerEntry> ResolveEntries(string name)
    {
        if (name.Equals("all", StringComparison.OrdinalIgnoreCase))
            return _entries;

        if (name.Equals("selected", StringComparison.OrdinalIgnoreCase))
        {
            var settings = AppSettings.Instance;
            var saved = settings.SelectedEntries;
            return _entries
                .Where(e => settings.HasSavedCleanerSelection
                    ? saved.Contains(e.Name)
                    : e.Default && !CategoryResolver.TryMapLangSecRef(e).Name.StartsWith("Dangerous ", StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (name.StartsWith("category ", StringComparison.OrdinalIgnoreCase))
        {
            var catName = name["category ".Length..].Trim();
            return _entries
                .Where(e => CategoryResolver.TryMapLangSecRef(e).Name
                    .Contains(catName, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        var single = FindEntry(name);
        return single is not null ? [single] : [];
    }

    // Distinct category names from the loaded entries, sorted alphabetically
    private List<string> CategoryNames() =>
        _entries.Select(e => CategoryResolver.TryMapLangSecRef(e).Name)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(n => n)
                .ToList();

    // Exact match wins, falls back to first partial match
    private CleanerEntry? FindEntry(string name) =>
        _entries.FirstOrDefault(e => e.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
        ?? _entries.FirstOrDefault(e => e.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
}
