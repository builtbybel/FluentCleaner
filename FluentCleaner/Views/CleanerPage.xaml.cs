using System.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FluentCleaner.Services;
using FluentCleaner.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;

namespace FluentCleaner.Views;

/// <summary>Cleaner page: entry tree on the left, results on the right, one footer.</summary>
public sealed partial class CleanerPage : Page, ISearchablePage, IRefreshablePage, IPaletteSource
{
    public CleanerPageViewModel ViewModel { get; } = new();
    public DatabasesViewModel Databases { get; } = new();   // the "Database" link down in the footer and its dialog

    private bool _loaded;
    private bool _sortByName;
    private bool _sortDescending = true;

    public CleanerPage()
    {
        InitializeComponent();

        ViewModel.PropertyChanged += OnViewModelPropertyChanged;
        Databases.Changed += Refresh;   // flipped a switch, updated, installed a pack? fresh rules right here, same as F5

        // On Loaded, not in the ctor: measured 20 ms faster. The catalogue is preloaded at launch.
        Loaded += async (_, _) =>
        {
            if (_loaded) return;
            _loaded = true;

            ShowWhatsNewOnce();   // before the load, which saves a first run's selection
            await ViewModel.LoadWinapp2Async(CleanerPageViewModel.DatabasePaths());
            Databases.Refresh();  // the link's dot and tooltip, after the cleaner is up
        };
    }

    private void Databases_Click(object sender, RoutedEventArgs e) => OpenDatabases();

    // the palette and Plugins in the app menu open it too (host = where it shows). a second dialog on top isn't allowed, that one just doesn't open
    public async void OpenDatabases(FrameworkElement? host = null, int page = 0)
    {
        host ??= this;
        Databases.Refresh(fresh: true);
        try { await new DatabasesDialog(Databases, page) { XamlRoot = host.XamlRoot, RequestedTheme = host.ActualTheme }.ShowAsync(); }
        catch { }
        Databases.Refresh();   // the dot, if Winapp2 got updated in there
    }

    // Once after an update. A fresh install has no saved selection yet and gets nothing.
    // Saved right away, so the bar doesn't come back if someone just ignores it.
    private void ShowWhatsNewOnce()
    {
        var settings = AppSettings.Instance;
        var now = AppInfo.VersionString;
        if (settings.ModernLastVersion == now) return;

        if (settings.ModernLastVersion is not null || settings.HasSavedCleanerSelection)
        {
            UpdateNotice.Message = ResourceService.Fmt("St_UpdatedTo", now);
            UpdateNotice.IsOpen = true;
        }

        settings.ModernLastVersion = now;
        settings.Save();
    }

    private async void WhatsNew_Click(object sender, RoutedEventArgs e)
    {
        UpdateNotice.IsOpen = false;
        await AppLinks.OpenAsync(AppLinks.LatestRelease);
    }

    // --- ISearchablePage -----------------------------------------------------
    public void OnSearch(string text) => ViewModel.SearchText = text;

    // the count in the status bar is a link, links have no Flyout of their own
    private void Menu_Click(object sender, RoutedEventArgs e) => FlyoutBase.ShowAttachedFlyout((FrameworkElement)sender);

    // Applying a seed runs Analyze, which only scans visible entries, so the filter goes.
    private async void ShareSelection_Click(object sender, RoutedEventArgs e)
    {
        (Application.Current as App)?.MainWindow?.ClearSearch();
        await FluentSeedDialog.OpenAsync(ViewModel, XamlRoot, ActualTheme);
    }

    // F5 and Refresh in the app menu. CanExecute keeps a second load from starting while one runs
    public void Refresh()
    {
        if (ViewModel.RefreshCommand.CanExecute(null))
            ViewModel.RefreshCommand.Execute(null);
    }

    // --- Sorting -------------------------------------------------------------

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        // a new scan sorts biggest first again, so the arrow goes back to Size
        if (e.PropertyName == nameof(ViewModel.IsBusy) && ViewModel.IsBusy)
        {
            _sortByName = false;
            _sortDescending = true;
            ShowSortGlyph();
        }
    }

    // Offered in the run header after a clean that skipped files (OfferElevation).
    private void RestartElevated_Click(object sender, RoutedEventArgs e)
    {
        var exe = AppPaths.ExePath;
        if (string.IsNullOrEmpty(exe)) return;

        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = exe,
                UseShellExecute = true,
                Verb = "runas"
            });
            Application.Current.Exit();
        }
        catch { }   // UAC declined
    }

    // --- Sorting -------------------------------------------------------------

    private void SortBySize_Click(object sender, RoutedEventArgs e) => Sort(byName: false);
    private void SortByName_Click(object sender, RoutedEventArgs e) => Sort(byName: true);

    // same column again flips the order, a new column starts with biggest first or A-Z, like Explorer
    private void Sort(bool byName)
    {
        _sortDescending = byName == _sortByName ? !_sortDescending : !byName;
        _sortByName = byName;
        ViewModel.SortResultLines(_sortByName, _sortDescending);
        ShowSortGlyph();
    }

    // arrow only on the column that sorts, down = descending
    private void ShowSortGlyph()
    {
        NameSortGlyph.Glyph = SizeSortGlyph.Glyph = _sortDescending ? "" : "";
        NameSortGlyph.Visibility = _sortByName ? Visibility.Visible : Visibility.Collapsed;
        SizeSortGlyph.Visibility = _sortByName ? Visibility.Collapsed : Visibility.Visible;
    }

    // --- List interaction ----------------------------------------------------

    private void ResultsListView_ItemClick(object sender, ItemClickEventArgs e)
    {
        // click the open one again = close the panel
        if (e.ClickedItem is ScanResultLine line && line.Result is not null)
            ViewModel.SelectedResultLine = line == ViewModel.SelectedResultLine ? null : line;
    }

    private void DetailList_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is not DetailLine { IsHeader: false } line) return;
        var path = line.Text;
        if (string.IsNullOrWhiteSpace(path) || path.StartsWith("HK", StringComparison.OrdinalIgnoreCase)) return;

        System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{path}\"");
    }

    // --- Exclusions ----------------------------------------------------------

    private void ExcludeFile_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not MenuFlyoutItem { Tag: string path } || string.IsNullOrWhiteSpace(path)) return;
        if (path.StartsWith("HK", StringComparison.OrdinalIgnoreCase)) return;

        var dir = Path.GetDirectoryName(path);
        var file = Path.GetFileName(path);
        if (string.IsNullOrEmpty(dir) || string.IsNullOrEmpty(file)) return;

        AddGlobalExclusion($"FILE|{dir}|{file}", ResourceService.Fmt("St_ExcludedFile", file));
    }

    private void ExcludeFolder_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not MenuFlyoutItem { Tag: string path } || string.IsNullOrWhiteSpace(path)) return;
        if (path.StartsWith("HK", StringComparison.OrdinalIgnoreCase)) return;

        var dir = Path.GetDirectoryName(path);
        if (string.IsNullOrEmpty(dir)) return;

        AddGlobalExclusion($"PATH|{dir}", ResourceService.Fmt("St_ExcludedFolder", dir));
    }

    // "HKCU\Software\X → Value" excludes the key, value lines included
    private void ExcludeRegKey_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not MenuFlyoutItem { Tag: string path } || !path.StartsWith("HK", StringComparison.OrdinalIgnoreCase)) return;

        var arrow = path.IndexOf(" → ", StringComparison.Ordinal);
        var key = arrow >= 0 ? path[..arrow] : path;
        AddGlobalExclusion($"REG|{key}", ResourceService.Fmt("St_ExcludedFolder", key));
    }

    private void AddGlobalExclusion(string rule, string status)
    {
        var settings = AppSettings.Instance;
        if (settings.GlobalExclusions.Contains(rule, StringComparer.OrdinalIgnoreCase)) return;

        settings.GlobalExclusions.Add(rule);
        settings.GlobalExclusionsEnabled = true;
        settings.Save();
        ViewModel.StatusText = status;
    }

    // --- Entry actions -------------------------------------------------------

    private async void EntryAnalyze_Click(object sender, RoutedEventArgs e)
    {
        if (sender is MenuFlyoutItem { Tag: CleanerEntryViewModel vm })
            await ViewModel.AnalyzeSingleEntryAsync(vm);
    }

    private async void EntryClean_Click(object sender, RoutedEventArgs e)
    {
        if (sender is MenuFlyoutItem { Tag: CleanerEntryViewModel vm })
            await CleanEntryAsync(vm);
    }

    // takes the entry straight from the result, the tree may be filtered by the search
    private async void CleanDetail_Click(object sender, RoutedEventArgs e)
    {
        if (ViewModel.SelectedResultLine?.Result?.Entry is { } entry)
            await CleanEntryAsync(new CleanerEntryViewModel(entry));
    }

    //the command palette (Ctrl+K): Database, the two buttons, admin, and from two letters on the entries that match
    // all loaded entries, not just what a search left in the tree. analyze or clean each, same road as the right-click menu
    public IEnumerable<PaletteItem> CommandsFor(string text)
    {
        var plugins = ResourceService.Get("LnkPlugins/Text");   // "database" still finds it
        if (plugins.Contains(text, StringComparison.CurrentCultureIgnoreCase) || ResourceService.Get("SectionDatabase/Text").Contains(text, StringComparison.CurrentCultureIgnoreCase))
            yield return new("", plugins, "", () => OpenDatabases());
        // Analyze and Run Cleaner like the buttons down right, only when they'd work. admin like the run header offers it
        var analyze = ResourceService.Get("BtnAnalyze/Content");
        if (ViewModel.AnalyzeCommand.CanExecute(null) && analyze.Contains(text, StringComparison.CurrentCultureIgnoreCase)) yield return new("", analyze, "", () => ViewModel.AnalyzeCommand.Execute(null));
        var run = ResourceService.Get("BtnRunCleaner/Content");
        if (ViewModel.CanRunCleaner && run.Contains(text, StringComparison.CurrentCultureIgnoreCase)) yield return new("", run, "", () => RunCleaner_Click(this, new()));
        var admin = ResourceService.Get("BtnRestartElevated/Text");
        if (!WinSysCleaner.IsElevated && !AppPaths.IsPackaged && admin.Contains(text, StringComparison.CurrentCultureIgnoreCase)) yield return new("", admin, "", () => RestartElevated_Click(this, new()));
        if (text.Length < 2) yield break;

        // whole categories first, folder icon so they don't pass for an entry. only the ticked ones get analyzed or cleaned
        foreach (var cat in ViewModel.Categories.Where(c => c.DisplayName.Contains(text, StringComparison.CurrentCultureIgnoreCase)).Take(3))
        {
            yield return new("", cat.AnalyzeText, "", async () => await ViewModel.AnalyzeCategoryAsync(cat));
            yield return new("", cat.CleanText, "", async () => await CleanCategoryAsync(cat));
        }

        foreach (var entry in ViewModel.LoadedEntries.Where(x => x.Name.Contains(text, StringComparison.CurrentCultureIgnoreCase)).Take(6))
        {
            // its row in the tree if it has one (size badge stays right), else a fresh one like the detail pane does
            var e = ViewModel.Categories.SelectMany(c => c.Entries).FirstOrDefault(v => v.Entry == entry) ?? new CleanerEntryViewModel(entry);
            yield return new("", ResourceService.Fmt("MenuAnalyzeNamed", e.Name), "", async () => await ViewModel.AnalyzeSingleEntryAsync(e));
            yield return new("", ResourceService.Fmt("MenuCleanNamed", e.Name), "", async () => await CleanEntryAsync(e));
        }
    }

    // same browser check and warnings as every other Clean button
    private async Task CleanEntryAsync(CleanerEntryViewModel vm)
    {
        if (!await CheckRunningBrowsersAsync(new[] { vm })) return;
        if (!await ConfirmWarningsAsync(ViewModel.GetWarningsForEntry(vm))) return;

        await ViewModel.CleanSingleEntryAsync(vm);
    }

    private async void EntryExplain_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not MenuFlyoutItem { Tag: CleanerEntryViewModel vm }) return;

        var textBlock = new TextBlock
        {
            Text = ResourceService.Get("DlgExplainThinking"),
            TextWrapping = TextWrapping.Wrap,
            MaxWidth = 400
        };

        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            RequestedTheme = ActualTheme,
            Title = vm.Name,
            CloseButtonText = ResourceService.Get("DlgExplainClose"),
            Content = textBlock
        };

        var showTask = dialog.ShowAsync().AsTask();
        textBlock.Text = await AiExplainer.ExplainAsync(vm.Entry);
        await showTask;
    }

    private void EntrySource_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not MenuFlyoutItem { Tag: CleanerEntryViewModel vm }) return;
        RuleLabPage.Open(vm.ShortName, vm.Entry.RawText);
    }

    // --- Category actions ----------------------------------------------------

    private async void CatAnalyze_Click(object sender, RoutedEventArgs e)
    {
        if (sender is MenuFlyoutItem { Tag: CleanerCategoryViewModel vm })
            await ViewModel.AnalyzeCategoryAsync(vm);
    }

    private async void CatClean_Click(object sender, RoutedEventArgs e)
    {
        if (sender is MenuFlyoutItem { Tag: CleanerCategoryViewModel vm })
            await CleanCategoryAsync(vm);
    }

    // the ticked ones in the category, after the same browser check and warnings. right-click and command palette both go here
    private async Task CleanCategoryAsync(CleanerCategoryViewModel vm)
    {
        if (!await CheckRunningBrowsersAsync(vm.Entries.Where(entry => entry.IsSelected).ToList())) return;
        if (!await ConfirmWarningsAsync(ViewModel.GetWarningsForCategory(vm))) return;

        await ViewModel.CleanCategoryAsync(vm);
    }

    private async void RunCleaner_Click(object sender, RoutedEventArgs e)
    {
        if (!ViewModel.RunCleanerCommand.CanExecute(null)) return;

        // cleaning goes by everything ticked, so the warnings must see everything too, not just what the search shows
        (Application.Current as App)?.MainWindow?.ClearSearch();
        if (!await CheckRunningBrowsersAsync()) return;
        if (!await ConfirmWarningsAsync(ViewModel.GetWarningsForSelectedEntries())) return;

        await ((IAsyncRelayCommand)ViewModel.RunCleanerCommand).ExecuteAsync(null);
    }

    // --- Safety prompts ------------------------------------------------------

    private static readonly (string Process, string DisplayName, int[] LangSecRefs)[] KnownBrowsers =
    [
        ("chrome",  "Google Chrome",   [3029]),
        ("firefox", "Mozilla Firefox", [3026]),
        ("msedge",  "Microsoft Edge",  [3006]),
        ("opera",   "Opera",           [3027, 3035]),
        ("brave",   "Brave",           [3034]),
        ("vivaldi", "Vivaldi",         [3033]),
    ];

    private async Task<bool> CheckRunningBrowsersAsync(IEnumerable<CleanerEntryViewModel>? selectedEntries = null)
    {
        if (AppSettings.Instance.HideWarnings) return true;   // user said don't ask, Settings > General
        var selectedCodes = (selectedEntries ?? ViewModel.Categories.SelectMany(c => c.Entries).Where(entry => entry.IsSelected))
            .Select(entry => entry.Entry.LangSecRef ?? -1)
            .ToHashSet();

        var running = KnownBrowsers
            .Where(b => b.LangSecRefs.Any(selectedCodes.Contains))
            .Where(b => System.Diagnostics.Process.GetProcessesByName(b.Process).Length > 0)
            .Select(b => b.DisplayName)
            .ToList();

        if (running.Count == 0) return true;

        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            RequestedTheme = ActualTheme,
            Title = ResourceService.Get("DlgBrowsersTitle"),
            PrimaryButtonText = ResourceService.Get("DlgBrowsersContinue"),
            CloseButtonText = ResourceService.Get("DlgBrowsersCancel"),
            DefaultButton = ContentDialogButton.Close,
            Content = ResourceService.Fmt("DlgBrowsersMessage", string.Join(", ", running))
        };

        return await dialog.ShowAsync() == ContentDialogResult.Primary;
    }

    private async Task<bool> ConfirmWarningsAsync(IReadOnlyList<string> warnings)
    {
        if (warnings.Count == 0 || AppSettings.Instance.HideWarnings) return true;

        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            RequestedTheme = ActualTheme,
            Title = ResourceService.Get("DlgWarningTitle"),
            PrimaryButtonText = ResourceService.Get("DlgWarningContinue"),
            CloseButtonText = ResourceService.Get("DlgWarningCancel"),
            DefaultButton = ContentDialogButton.Close,
            Content = new ScrollViewer
            {
                MaxHeight = 360,
                Content = new TextBlock
                {
                    Text =
                        ResourceService.Get("DlgWarningMessage") +
                        $"{Environment.NewLine}{Environment.NewLine}" +
                        string.Join($"{Environment.NewLine}{Environment.NewLine}", warnings),
                    TextWrapping = TextWrapping.Wrap
                }
            }
        };

        return await dialog.ShowAsync() == ContentDialogResult.Primary;
    }
}
