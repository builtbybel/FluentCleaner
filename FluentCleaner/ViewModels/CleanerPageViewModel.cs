using FluentCleaner.Models;
using FluentCleaner.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace FluentCleaner.ViewModels;

// Everything the Cleaner page shows lives here. XAML stays dumb, the services do the dirty work
public partial class CleanerPageViewModel : ObservableObject
{
    // --- Services & fields --------------------------------------------------
    private readonly CleaningService   _cleaner       = new(new CleanerHost());
    private readonly CustomEntryService _customService = new();

    private readonly List<ScanResult> _lastScan = [];       // hand-off between "Analyze" and "Clean"
    private List<CleanerEntry> _loadedEntries    = [];      // installed main-DB entries + all enabled custom entries (custom skips IsInstalled)
    private int _loadedDatabaseRevision = -1;
    private bool _suppressSave;                             // prevents N disk writes when SelectAll/SelectNone fires per-entry callbacks
    private CancellationTokenSource? _cts;                  // lives only during an active scan or clean; null = nothing running
    private bool _scanCancelled;                            // last Analyze got cancelled, Run Cleaner won't clean that half scan

    // --- Observable state ---------------------------------------------------
    [ObservableProperty] public partial ObservableCollection<CleanerCategoryViewModel> Categories { get; set; } = [];    // left panel: category tree
    [ObservableProperty] public partial ObservableCollection<ScanResultLine>           ResultLines { get; set; } = [];    // right panel: per-app results after Analyze
    [ObservableProperty] public partial ObservableCollection<DetailLine>               DetailLines { get; set; } = [];    // right panel: file/registry paths when a result row is open
    [ObservableProperty] public partial ScanResultLine?                                SelectedResultLine { get; set; }   // which result row is currently open in detail view
    [ObservableProperty] public partial string  SearchText { get; set; } = "";                                            // search box
    [ObservableProperty] public partial string  StatusText { get; set; } = ResourceService.Get("St_Loading");                     // run header above the results
    [ObservableProperty] public partial string  TotalSize     { get; set; } = "";                                        // sum of all scan results
    [ObservableProperty] public partial int     CatalogueCount { get; set; }                                             // entries in the databases, before the installed check
    [ObservableProperty] public partial double  ScanProgress  { get; set; }                                               // 0–100; drives the real progress bar
    [ObservableProperty] public partial bool    IsBusy        { get; set; }                                               // locked while a scan or clean is running
    [ObservableProperty] public partial bool    OfferElevation { get; set; }                                              // last clean skipped files and we're not admin: header offers a restart
    [ObservableProperty] public partial bool    IsCleanDone    { get; set; }                                              // Run Cleaner finished: header shows the check
    [ObservableProperty] public partial bool    IsIndeterminate { get; set; }                                             // single entry runs have no steps, bar just moves

    public string ProgressLabel => $"{ScanProgress:0}%";                                                                   // text next to progress bar

    //worked out from the stuff above, no state of their own
    public bool   IsEmpty       => Categories.Count == 0;                          // left panel is empty (nothing loaded yet)
    public bool   IsNotEmpty    => Categories.Count > 0;                           // left panel has content
    public bool   IsShowingDetail  => SelectedResultLine is not null;              // detail panel right of the results is open
    public string SelectedAppName  => SelectedResultLine?.AppName ?? "";           // name of the open entry shown in the detail header
    public string SelectedWarning  => SelectedResultLine?.Result?.Entry.Warning ?? ""; // Winapp2 warning of the open entry, next to Delete
    public bool   HasSelectedWarning => SelectedWarning.Length > 0;
    public bool   CanRunCleaner    => !IsBusy && IsCatalogueCurrent && Categories.Count > 0;
    internal bool IsCatalogueCurrent => _loadedDatabaseRevision == AppSettings.DatabaseRevision;
    public bool   IsNotBusy        => !IsBusy;                                     // flips the Analyze/Cancel button: true =show Analyze, false =show Cancel
    public bool   HasRun           => TotalSize.Length > 0 || ResultLines.Count > 0 || (IsBusy && Categories.Count > 0); // run header: from the first run on (also single entry), not during the start-up load

    // --- Property change hooks ----------------------------------------------

    // click on a result row opens the detail panel next to the list
    partial void OnSelectedResultLineChanged(ScanResultLine? value)
    {
        OnPropertyChanged(nameof(IsShowingDetail));
        OnPropertyChanged(nameof(SelectedAppName));
        OnPropertyChanged(nameof(SelectedWarning));
        OnPropertyChanged(nameof(HasSelectedWarning));        RebuildDetailLines(value);
    }

    // Search rebuilds the visible category list from scratch; just simple, no weird state to debug
    partial void OnSearchTextChanged(string value)
    {
        RebuildVisibleCategories();
        if (!string.IsNullOrWhiteSpace(value)) SetAllExpanded(true); //results are useless if they're all collapsed
        RefreshCategoryState();
    }

    // keep the progress/1-100 label in sync with the bar
    partial void OnScanProgressChanged(double value) => OnPropertyChanged(nameof(ProgressLabel));

    // Results only ever change inside a run, so TotalSize and IsBusy cover the header's visibility.
    partial void OnTotalSizeChanged(string value) => OnPropertyChanged(nameof(HasRun));

    partial void OnIsBusyChanged(bool value)
    {
        AnalyzeCommand.NotifyCanExecuteChanged();
        RunCleanerCommand.NotifyCanExecuteChanged();
        RefreshCommand.NotifyCanExecuteChanged();
        OnPropertyChanged(nameof(CanRunCleaner));
        OnPropertyChanged(nameof(IsNotBusy));   // flips the Analyze<>Cancel button pair in the XAML
        OnPropertyChanged(nameof(HasRun));
    }

    // --- Commands -----------------------------------------------------------
    [RelayCommand] private void Cancel() => _cts?.Cancel();  // Abort the active scan or clean; the running async method catches OperationCanceledException and resets IsBusy
    [RelayCommand] private void SelectAll()      => SetAll(_ => true);
    [RelayCommand] private void SelectNone()     => SetAll(_ => false);
    [RelayCommand] private void SelectDefaults() => SetAll(e => e.Entry.Default);   // the Default=True/False values from the database

    // Back button in the detail pane.
    [RelayCommand] private void ClearDetail() => SelectedResultLine = null;

    // Cleans only the entry currently shown in the detail pane.
    [RelayCommand] private async Task CleanSelected()
    {
        var entry = Categories.SelectMany(c => c.Entries)
                              .FirstOrDefault(e => e.Name == SelectedResultLine?.AppName);
        if (entry is not null) await CleanSingleEntryAsync(entry);
    }

    // --- Load ---------------------------------------------------------------
    // Parse Winapp2, keep only installed apps, then build the left pane from that.
    [RelayCommand(CanExecute = nameof(CanRefresh))]
    private Task RefreshAsync() => LoadCatalogueAsync();
    private bool CanRefresh() => !IsBusy;

    internal Task EnsureCatalogueCurrentAsync() =>
        IsCatalogueCurrent || IsBusy ? Task.CompletedTask : LoadCatalogueAsync();

    private async Task LoadCatalogueAsync()
    {
        IsBusy = true;
        ClearResults();
        _scanCancelled = false;
        TotalSize = "";
        StatusText = ResourceService.Get("St_ParsingDatabases");

        try
        {
            do
            {
                var revision = AppSettings.DatabaseRevision;
                var paths = DatabasePaths();
                var preload = _preload;
                _preload = null;

                Catalogue catalogue;
                string status;
                try
                {
                    catalogue = preload is { } p && p.Revision == revision &&
                                p.Paths.SequenceEqual(paths, StringComparer.OrdinalIgnoreCase)
                        ? await p.Read
                        : await ReadCatalogueAsync(paths);
                    status = ResourceService.Fmt("St_AnalysisReady", catalogue.Installed.Count, catalogue.Total);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    catalogue = new Catalogue([], 0);
                    status = ResourceService.Fmt("St_DatabaseReadFailed", ex.Message);
                }

                // A download or another settings change can complete while the files are being read.
                if (revision != AppSettings.DatabaseRevision) continue;

                _loadedEntries = catalogue.Installed;
                _loadedDatabaseRevision = revision;
                CatalogueCount = catalogue.Total;
                StatusText = status;
                RebuildVisibleCategories();
                if (!string.IsNullOrWhiteSpace(SearchText)) SetAllExpanded(true);
                RefreshCategoryState();
            } while (!IsCatalogueCurrent);
        }
        finally
        {
            IsBusy = false;
            _ready.TrySetResult();
        }
    }

    // --- FluentSeeds (the rest lives in FluentSeedDialog) --------------------

    private readonly TaskCompletionSource _ready = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public Task Ready => _ready.Task;                                   // first catalogue load is in
    public IReadOnlyList<CleanerEntry> LoadedEntries => _loadedEntries;

    // replaces the whole selection (saved + visible), one write
    public void ApplySelection(IEnumerable<string> names)
    {
        var set = names.ToHashSet(StringComparer.OrdinalIgnoreCase);
        AppSettings.Instance.SelectedEntries = set;
        AppSettings.Instance.CleanerSelectionInitialized = true;
        AppSettings.Instance.Save();

        _suppressSave = true;
        foreach (var entry in Categories.SelectMany(c => c.Entries))
            entry.IsSelected = set.Contains(entry.Name);
        _suppressSave = false;
    }

    // --- Catalogue read -----------------------------------------------------

    // installed entries + total count in the databases
    public sealed record Catalogue(List<CleanerEntry> Installed, int Total);

    // Started by App right after the window shows, handed to the first page load.
    private static (int Revision, List<string> Paths, Task<Catalogue> Read)? _preload;

    public static List<string> DatabasePaths() => AppSettings.Instance.ResolveDatabasePaths().ToList();

    // reads Winapp2 in the background while the first tab gets built (list was 260 ms late before)
    public static void StartPreload()
    {
        var paths = DatabasePaths();
        _preload = (AppSettings.DatabaseRevision, paths, ReadCatalogueAsync(paths));
    }

    // parse, dedupe, installed check, custom entries;no UI, so it can run before the page exists
    private static Task<Catalogue> ReadCatalogueAsync(IList<string> paths) => Task.Run(async () =>
    {
        var parser = new Winapp2Parser();
        var all = new List<CleanerEntry>();
        foreach (var path in paths)
            all.AddRange(await parser.ParseFileAsync(path));

        // Deduplicate entries that appear in multiple databases (by name)
        all = all.DistinctBy(e => e.Name, StringComparer.OrdinalIgnoreCase).ToList();

        // parallel, it's mostly waiting on disk/registry. new detector each time, no stale cache
        var detection = new DetectionService();
        var installed = all.AsParallel().AsOrdered().Where(detection.IsInstalled).ToList();

        // Layer the user's custom entries on top (skip IsInstalled)
        installed.RemoveAll(e => e.IsCustom);
        installed.AddRange(await new CustomEntryService().LoadEnabledEntriesAsync());

        return new Catalogue(installed, all.Count);
    });

    // --- Custom Entries ------------------------------------------------------------
    // Re-reads only the Custom/folder;skips the full Winapp2 reload.
    // CleanerPage calls this on every visit so changes from CustomPage show up immediately
    public async Task RefreshCustomEntriesAsync()
    {
        if (IsBusy || !IsCatalogueCurrent) return;
        var catalogue = _loadedEntries;
        var customEntries = await _customService.LoadEnabledEntriesAsync();
        if (IsBusy || !IsCatalogueCurrent || !ReferenceEquals(catalogue, _loadedEntries)) return;

        _loadedEntries.RemoveAll(e => e.IsCustom);
        _loadedEntries.AddRange(customEntries);
        RebuildVisibleCategories();
        RefreshCategoryState();
    }

    // --- Analyze & Clean ----------------------------------------------------
    //  Same two operations (Analyze / Clean) exist at three scopes:
    //
    //    All entries   >>  AnalyzeAsync()             RunCleanerAsync()       << toolbar buttons
    //    Single entry  >>  AnalyzeSingleEntryAsync()  CleanSingleEntryAsync() << row context menu
    //    Category      >>  AnalyzeCategoryAsync()     CleanCategoryAsync()    << category context menu
    //
    //  All six ultimately route through:
    //    AnalyzeEntryInternalAsync()  — one entry at a time, builds the ScanResult
    //    EnsureEntryScanAsync()       — scans on demand if not yet done
    //    CleanResultsAsync()          — shared delete loop

    // --- All entries --------------------------------------------------------

    // Full scan over whatever is currently checked.
    [RelayCommand(CanExecute = nameof(CanAnalyze))]
    private async Task AnalyzeAsync()
    {
        var selected = GetSelectedEntries();
        if (selected.Count == 0) { StatusText = ResourceService.Get("St_NothingSelected"); return; }

        BeginResultsRun(ResourceService.Get("St_Scanning"));
        _scanCancelled = false;

        using var cts = new CancellationTokenSource();
        _cts = cts;

        try
        {
            long totalBytes = 0; int totalFiles = 0; int totalReg = 0; int done = 0;
            int total = selected.Count;
            var progress = new Progress<string>(msg =>
                StatusText = msg);             //live percent + entry name

            foreach (var entry in selected)
            {
                var result = await AnalyzeEntryInternalAsync(entry, progress, keepDetailSelection: false, cts.Token);
                totalBytes += result.TotalBytes;
                totalFiles += result.FilesToDelete.Count;
                totalReg   += result.RegistryToDelete.Count;
                TotalSize    = ScanResult.FormatBytes(totalBytes);                      //live size counter
                ScanProgress = ++done * 100.0 / total;                                  //progress per entry
            }
            SortResultLines();  //biggest entries first
            StatusText = ResourceService.Fmt("St_ScanComplete", totalFiles, totalReg, TotalSize);
        }
        catch (OperationCanceledException)
        {
            StatusText = ResourceService.Get("St_ScanCancelled");
            TotalSize  = "";
            _scanCancelled = true;
        }
        finally
        {
            _cts   = null;
            IsBusy = false;
        }
    }

    // nothing loaded, nothing to analyze
    private bool CanAnalyze() => CanRunCleaner;

    // Full clean pass over the last scan results.
    [RelayCommand(CanExecute = nameof(CanClean))]
    private async Task RunCleanerAsync()
    {
        //no scan yet? fine, we just do one first. cancelled halfway = the user wants out, not a partial clean
        if (_lastScan.Count == 0)
        {
            await AnalyzeAsync();
            if (_scanCancelled) return;
        }

        // found nothing: don't start deleting
        if (_lastScan.Count == 0 || !CanClean()) return;

        IsBusy             = true;
        SelectedResultLine = null;
        ScanProgress       = 0;                                                     // reset from Analyze's 100%
        IsCleanDone        = false;
        StatusText         = ResourceService.Get("St_Cleaning");

        using var cts = new CancellationTokenSource();
        _cts = cts;

        long freedBytes = 0;
        int  removed    = 0;
        try
        {
            var scannedBytes          = _lastScan.Sum(r => r.TotalBytes);
            (removed, freedBytes)     = await CleanResultsAsync(_lastScan.ToList(), new Progress<string>(msg => StatusText = msg), cts.Token);
            var skippedBytes          = scannedBytes - freedBytes;

            // list stays empty after cleaning (like Classic), header shows the check and what got freed
            _lastScan.Clear();
            ClearAllEntrySizes();

            TotalSize      = ScanResult.FormatBytes(freedBytes);
            IsCleanDone    = true;
            // admin rights might get the rest. not in the Store build, it can't elevate (no allowElevation)
            OfferElevation = skippedBytes > 0 && !WinSysCleaner.IsElevated && !AppPaths.IsPackaged;
            StatusText = skippedBytes > 0
                ? ResourceService.Fmt("St_CleanDone", ScanResult.FormatBytes(freedBytes), ScanResult.FormatBytes(skippedBytes))
                : ResourceService.Fmt("St_CleanDoneSimple", removed, ScanResult.FormatBytes(freedBytes));
        }
        catch (OperationCanceledException)
        {
            //cancelled halfway. what's gone is gone, the rest stays in the list so you see what's left
            UpdateTotalsFromLastScan();
            StatusText = freedBytes > 0
                ? ResourceService.Fmt("St_CleanCancelledBytes", ScanResult.FormatBytes(freedBytes))
                : ResourceService.Get("St_CleanCancelled");
        }
        finally
        {
            _cts   = null;
            IsBusy = false;
        }

        // history line + the user's post-clean commands, see PostCleanService
        PostCleanService.RecordHistory(freedBytes, removed);
        await PostCleanService.RunTasksAsync();
    }

    // Same rule as Analyze: no loaded entries, no cleaning.
    private bool CanClean() => CanRunCleaner;

    // --- Single entry -------------------------------------------------------

    // Quick scan for a single entry from the little context menu, here [...] button
    public async Task AnalyzeSingleEntryAsync(CleanerEntryViewModel entryVm)
    {
        if (!CanAnalyze() || !_loadedEntries.Contains(entryVm.Entry)) return;

        IsBusy             = true;
        IsIndeterminate    = true;
        IsCleanDone        = false;
        ScanProgress       = 0;
        SelectedResultLine = null;

        using var cts = new CancellationTokenSource();
        _cts = cts;

        try
        {
            var result = await AnalyzeEntryInternalAsync(entryVm.Entry,
                new Progress<string>(msg => StatusText = msg), keepDetailSelection: true, cts.Token);

            StatusText   = ResourceService.Fmt("St_EntryScanned", entryVm.Name, result.FilesToDelete.Count, result.RegistryToDelete.Count);
            ScanProgress = 100;
            UpdateTotalsFromLastScan();
        }
        catch (OperationCanceledException)
        {
            StatusText = ResourceService.Get("St_ScanCancelled");
        }
        finally
        {
            _cts            = null;
            IsIndeterminate = false;
            IsBusy          = false;
        }
    }

    // Clean one entry. If it was never scanned, we scan it on the fly first
    public async Task CleanSingleEntryAsync(CleanerEntryViewModel entryVm)
    {
        if (!CanClean() || !_loadedEntries.Contains(entryVm.Entry)) return;

        IsBusy             = true;
        IsIndeterminate    = true;
        IsCleanDone        = false;
        ScanProgress       = 0;
        SelectedResultLine = null;

        using var cts = new CancellationTokenSource();
        _cts = cts;

        try
        {
            var result = await EnsureEntryScanAsync(entryVm, new Progress<string>(msg => StatusText = msg), cts.Token);

            if (result.FilesToDelete.Count == 0 && result.RegistryToDelete.Count == 0)
            {
                StatusText   = ResourceService.Fmt("St_EntryNothingToClean", entryVm.Name);
                ScanProgress = 100;
                return;
            }

            var (removed, freedBytes) = await _cleaner.CleanAsync(result, new Progress<string>(msg => StatusText = msg), cts.Token);
            RemoveScanResult(result);
            entryVm.SizeText = "";

            UpdateTotalsFromLastScan();
            StatusText   = ResourceService.Fmt("St_EntryCleanDone", entryVm.Name, removed, ScanResult.FormatBytes(freedBytes));
            ScanProgress = 100;
            IsCleanDone  = true;   // green like Run Cleaner
        }
        catch (OperationCanceledException)
        {
            UpdateTotalsFromLastScan();
            StatusText = ResourceService.Get("St_CleanCancelled");
        }
        finally
        {
            _cts            = null;
            IsIndeterminate = false;
            IsBusy          = false;
        }
    }

    // --- Category -----------------------------------------------------------

    // Batch scan for one whole category.
    public async Task AnalyzeCategoryAsync(CleanerCategoryViewModel categoryVm)
    {
        if (!CanAnalyze() || !Categories.Contains(categoryVm)) return;

        BeginResultsRun(ResourceService.Fmt("St_CategoryScanning", categoryVm.Name));

        using var cts = new CancellationTokenSource();
        _cts = cts;

        try
        {
            var selected = categoryVm.Entries.Where(e => e.IsSelected).ToList();
            int done = 0, total = selected.Count;
            var progress = new Progress<string>(msg =>
                StatusText = msg);

            foreach (var entryVm in selected)
            {
                await AnalyzeEntryInternalAsync(entryVm.Entry, progress, keepDetailSelection: false, cts.Token);
                ScanProgress = ++done * 100.0 / total;
            }

            UpdateTotalsFromLastScan();
            StatusText = ResourceService.Fmt("St_CategoryScanned", categoryVm.Name, selected.Count);
        }
        catch (OperationCanceledException)
        {
            StatusText = ResourceService.Get("St_ScanCancelled");
        }
        finally
        {
            _cts   = null;
            IsBusy = false;
        }
    }

    // Batch clean for one category. Missing scans are generated first so the user can stay lazy.
    public async Task CleanCategoryAsync(CleanerCategoryViewModel categoryVm)
    {
        if (!CanClean() || !Categories.Contains(categoryVm)) return;

        IsBusy             = true;
        IsCleanDone        = false;
        ScanProgress       = 0;
        SelectedResultLine = null;
        StatusText         = ResourceService.Fmt("St_CategoryCleaning", categoryVm.Name);
        var progress       = new Progress<string>(msg => StatusText = msg);

        // same frame as the other runs: Cancel works, and IsBusy can't get stuck if something throws
        using var cts = new CancellationTokenSource();
        _cts = cts;

        try
        {
            var selected = categoryVm.Entries.Where(e => e.IsSelected).ToList();
            foreach (var vm in selected.Where(vm => !_lastScan.Any(r => r.Entry == vm.Entry)))
                await AnalyzeEntryInternalAsync(vm.Entry, progress, keepDetailSelection: false, cts.Token);

            var results               = _lastScan.Where(r => selected.Any(vm => vm.Entry == r.Entry)).ToList();
            var (removed, freedBytes) = await CleanResultsAsync(results, progress, cts.Token);

            UpdateTotalsFromLastScan();
            StatusText   = ResourceService.Fmt("St_CategoryCleanDone", categoryVm.Name, removed, ScanResult.FormatBytes(freedBytes));
            ScanProgress = 100;
            IsCleanDone  = true;   // green like Run Cleaner
        }
        catch (OperationCanceledException)
        {
            UpdateTotalsFromLastScan();
            StatusText = ResourceService.Get("St_CleanCancelled");
        }
        finally
        {
            _cts   = null;
            IsBusy = false;
        }
    }

    // --- Warnings -----------------------------------------------------------

    // Warnings for the main "Run Cleaner" button.
    public IReadOnlyList<string> GetWarningsForSelectedEntries() =>
        BuildWarnings(Categories.SelectMany(c => c.Entries).Where(e => e.IsSelected));

    // Warnings for a single entry clean action.
    public IReadOnlyList<string> GetWarningsForEntry(CleanerEntryViewModel entryVm) =>
        BuildWarnings(new[] { entryVm });

    // Warnings for a category clean action (selected entries only).
    public IReadOnlyList<string> GetWarningsForCategory(CleanerCategoryViewModel categoryVm) =>
        BuildWarnings(categoryVm.Entries.Where(e => e.IsSelected));

    // same warning from 5 entries? show it once, not 5 times
    private static IReadOnlyList<string> BuildWarnings(IEnumerable<CleanerEntryViewModel> entries) =>
        entries
            .Where(e => !string.IsNullOrWhiteSpace(e.Warning))
            .Select(e => $"{e.Name}{Environment.NewLine}{e.Warning}")
            .Distinct(StringComparer.Ordinal)
            .ToList();

    // --- Private helpers ----------------------------------------------------

    // Also called by the Name and Size column headers in CleanerPage.
    public void SortResultLines(bool byName = false, bool descending = true)
    {
        var sorted = byName
            ? ResultLines.OrderBy(l => l.AppName, StringComparer.CurrentCultureIgnoreCase).ToList()
            : ResultLines.OrderBy(l => l.Result?.TotalBytes ?? 0).ToList();
        if (descending) sorted.Reverse();
        // refill instead of Move(): moving the biggest line to the top made the ListView scroll along and hide it
        ResultLines.Clear();
        foreach (var line in sorted) ResultLines.Add(line);
        OnPropertyChanged(nameof(SelectedResultLine));   // Clear() drops the highlight, put it back
    }

    //Search just rebuilds the whole list. Brute force, I know. A few thousand entries, nobody notices
    private void RebuildVisibleCategories()
    {
        var visible = string.IsNullOrWhiteSpace(SearchText)
            ? _loadedEntries
            : _loadedEntries.Where(e => e.Name.Contains(SearchText.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

        RebuildCategories(visible);
    }

    // Turn a flat entry list into grouped view models for the left pane.
    private void RebuildCategories(List<CleanerEntry> entries)
    {
        Categories.Clear();

        var groups = entries
            .Select(e => new { Entry = e, Category = CategoryResolver.TryMapLangSecRef(e) })
            .GroupBy(x => x.Category)
            .OrderBy(g => g.Key.Order)
            .ThenBy(g => g.Key.Name, StringComparer.OrdinalIgnoreCase);

        var settings = AppSettings.Instance;
        var saved = settings.SelectedEntries;

        foreach (var group in groups)
        {
            var catVm = new CleanerCategoryViewModel(group.Key.Name);
            foreach (var item in group.OrderBy(x => x.Entry.Name, StringComparer.OrdinalIgnoreCase))
            {
                var entryVm = new CleanerEntryViewModel(item.Entry);

                entryVm.IsSelected = settings.HasSavedCleanerSelection
                    ? saved.Contains(item.Entry.Name)
                    : item.Entry.Default;

                // every click saves right away. hand over the one row, not the visible list,
                // or a search would eat everything it hides
                entryVm.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName == nameof(CleanerEntryViewModel.IsSelected))
                        SaveSelection(entryVm);
                };

                catVm.Entries.Add(entryVm);
            }
            Categories.Add(catVm);
        }
    }

    // All the little "derived state" toggles live here so we do not forget one
    private void RefreshCategoryState()
    {
        OnPropertyChanged(nameof(IsEmpty));
        OnPropertyChanged(nameof(IsNotEmpty));
        OnPropertyChanged(nameof(CanRunCleaner));
        AnalyzeCommand.NotifyCanExecuteChanged();
        RunCleanerCommand.NotifyCanExecuteChanged();
    }

    // Resets all result state before a new scan or clean run
    private void BeginResultsRun(string status)
    {
        IsBusy = true;
        ClearResults();
        TotalSize = "0 B";
        StatusText = status;
    }

    private void ClearResults()
    {
        SelectedResultLine = null;
        ResultLines.Clear();
        _lastScan.Clear();
        OfferElevation = false;
        IsCleanDone = false;
        ScanProgress = 0;
    }

    // Snapshot the currently checked entries from the visible list
    private List<CleanerEntry> GetSelectedEntries() =>
        Categories.SelectMany(c => c.Entries).Where(e => e.IsSelected).Select(e => e.Entry).ToList();

    // --- Engine (shared by all three scopes above) --------------------------

    // The one place that actually scans, all three flavors end up here.
    //keepDetailSelection = open the detail view right after
    private async Task<ScanResult> AnalyzeEntryInternalAsync(CleanerEntry entry, IProgress<string> progress, bool keepDetailSelection, CancellationToken token = default)
    {
        RemoveScanResult(entry);        // Re-analyzing an entry should replace the old result, not stack duplicates forever

        var result = await _cleaner.AnalyzeAsync(entry, progress, token);
        _lastScan.Add(result);
        UpdateEntrySize(entry, result.TotalBytes > 0 ? result.FormattedSize : "");   // no "0 B" noise in the tree

        ScanResultLine? line = null;
        if (result.FilesToDelete.Count > 0 || result.RegistryToDelete.Count > 0)
        {
            line = new ScanResultLine(entry.Name, result.FilesToDelete.Count, result.RegistryToDelete.Count,
                                      result.FormattedSize, result);
            ResultLines.Add(line);
        }

        if (keepDetailSelection && line is not null)
            SelectedResultLine = line;

        return result;
    }

    // "Clean" without prior "Analyze"; scans on the fly before deleting.
    // Already have a result? Use it directly.
    private async Task<ScanResult> EnsureEntryScanAsync(CleanerEntryViewModel entryVm, IProgress<string> progress, CancellationToken token)
    {
        var existing = _lastScan.FirstOrDefault(r => r.Entry == entryVm.Entry);
        if (existing is not null) return existing;

        StatusText = ResourceService.Fmt("St_EntryScanningProgress", entryVm.Name);
        return await AnalyzeEntryInternalAsync(entryVm.Entry, progress, keepDetailSelection: false, token);
    }

    // the delete loop, shared by all three
    private async Task<(int count, long bytes)> CleanResultsAsync(List<ScanResult> results, IProgress<string> progress, CancellationToken token = default)
    {
        int  count = 0;
        long bytes = 0;
        int  done  = 0;
        int  total = results.Count;
        foreach (var result in results)
        {
            var (c, b) = await _cleaner.CleanAsync(result, progress, token);
            count += c;
            bytes += b;
            ScanProgress = ++done * 100.0 / total;                                  //live clean progress
            RemoveScanResult(result);
            UpdateEntrySize(result.Entry, "");
        }
        return (count, bytes);
    }

    //same thing when all we've got is the entry
    private void RemoveScanResult(CleanerEntry entry)
    {
        var existing = _lastScan.FirstOrDefault(r => r.Entry == entry);
        if (existing is not null) RemoveScanResult(existing);
    }

    // stale result out of both places, memory and screen
    private void RemoveScanResult(ScanResult result)
    {
        _lastScan.Remove(result);
        var line = ResultLines.FirstOrDefault(l => l.Result == result);
        if (line is not null) ResultLines.Remove(line);
    }

    // Keep the little size label next to a checkbox in sync with the latest scan.
    private void UpdateEntrySize(CleanerEntry entry, string sizeText)
    {
        var vm = Categories.SelectMany(c => c.Entries).FirstOrDefault(e => e.Entry == entry);
        if (vm is not null) vm.SizeText = sizeText;
    }

    // After a full clean pass, all per-entry size badges are stale anyway.
    private void ClearAllEntrySizes()
    {
        foreach (var entry in Categories.SelectMany(c => c.Entries))
            entry.SizeText = "";
    }

    // Recompute the big total on the right from the current in-memory scan list.
    private void UpdateTotalsFromLastScan()
    {
        TotalSize = _lastScan.Count > 0
            ? ScanResult.FormatBytes(_lastScan.Sum(r => r.TotalBytes))
            : "";
    }

    // detail rows for the open result, built as a list and set in one go.
    // adding row by row = one notification per path, 526,000 temp files froze the window
    private void RebuildDetailLines(ScanResultLine? line)
    {
        var rows = new List<DetailLine>();
        if (line?.Result is { } result)
        {
            AddDetailGroup(rows, ResourceService.Get("SuffixFiles"),    result.FilesToDelete);
            AddDetailGroup(rows, ResourceService.Get("SuffixRegistry"), result.RegistryToDelete.Select(r => r.ToString()));
        }
        DetailLines = new ObservableCollection<DetailLine>(rows);
    }

    // max paths shown per group;way more and the ListView draws rows over other elements (broken at 200,000).
    // display only, cleaning still deletes everything from the scan result
    private const int MaxDetailRows = 10_000;

    // The detail panel is just header rows plus plain text rows
    private static void AddDetailGroup(List<DetailLine> rows, string title, IEnumerable<string> lines)
    {
        var list = lines.ToList();
        if (list.Count == 0) return;
        //header wants a capital;the raw suffix is lowercase for the "3988 files" line
        if (title.Length > 0) title = char.ToUpper(title[0]) + title[1..];
        rows.Add(new DetailLine($"{title} ({list.Count})", IsHeader: true));
        foreach (var line in list.Take(MaxDetailRows))
            rows.Add(new DetailLine(line, IsHeader: false));

        // header style, not clickable, no exclude menu
        if (list.Count > MaxDetailRows)
            rows.Add(new DetailLine(ResourceService.Fmt("St_DetailMore", list.Count - MaxDetailRows), IsHeader: true));
    }

    // Select all / none / defaults: one write for the whole batch instead of one per checkbox
    private void SetAll(Func<CleanerEntryViewModel, bool> pick)
    {
        _suppressSave = true;
        foreach (var entry in Categories.SelectMany(c => c.Entries))
            entry.IsSelected = pick(entry);
        _suppressSave = false;
        SaveSelection();
    }

    private void SetAllExpanded(bool value)
    {
        foreach (var cat in Categories)
            cat.IsExpanded = value;
    }

    //select all/none/defaults. start from what's saved, only touch what's visible.
    //otherwise a search wipes the picks it hides
    private void SaveSelection()
    {
        if (_suppressSave) return;
        var selected = SavedSelection();
        foreach (var entry in Categories.SelectMany(c => c.Entries))
            if (entry.IsSelected) selected.Add(entry.Name); else selected.Remove(entry.Name);
        StoreSelection(selected);
    }

    // One checkbox clicked: read the saved set, flip that one entry, write it back.
    // Never save the visible list. During a search that's only the hits and everything
    // else would be gone. Learned that the hard way
    private void SaveSelection(CleanerEntryViewModel entry)
    {
        if (_suppressSave) return;
        var selected = SavedSelection();
        if (entry.IsSelected) selected.Add(entry.Name);
        else                  selected.Remove(entry.Name);
        StoreSelection(selected);
    }

    // The saved selection;seeded from the database defaults until the user saves one for the first time.
    private HashSet<string> SavedSelection() => AppSettings.Instance.HasSavedCleanerSelection
        ? AppSettings.Instance.SelectedEntries.ToHashSet(StringComparer.OrdinalIgnoreCase)
        : _loadedEntries.Where(e => e.Default).Select(e => e.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

    private static void StoreSelection(HashSet<string> selected)
    {
        AppSettings.Instance.SelectedEntries = selected;
        AppSettings.Instance.CleanerSelectionInitialized = true;
        AppSettings.Instance.Save();
    }
}
