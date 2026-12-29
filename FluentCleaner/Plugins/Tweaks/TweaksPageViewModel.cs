using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FluentCleaner.Services;
using FluentCleaner.Plugins.Tweaks;
using Microsoft.UI.Xaml.Controls;

namespace FluentCleaner.Plugins.Tweaks;

//tweaks page;no rules in here, everything comes from the ini files (TweakDatabase)
public sealed partial class TweaksPageViewModel : ObservableObject
{
    //rules for this PC, filtered
    public ObservableCollection<TweakRowViewModel> Rows { get; } = [];

    private List<TweakRowViewModel> _all = [];

    [ObservableProperty] public partial bool IsBusy { get; set; }
    [ObservableProperty] public partial string StatusText { get; set; } = "";
    [ObservableProperty] public partial double Progress { get; set; }
    [ObservableProperty] public partial string SearchText { get; set; } = "";

    public bool IsNotBusy => !IsBusy;
    public bool IsEmpty => Rows.Count == 0;

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(IsNotBusy));
        ApplyCommand.NotifyCanExecuteChanged();
    }

    partial void OnSearchTextChanged(string value) => Rebuild();

    // --- filters -------------------------------------------------------------

    //"All categories" + the ones used in the ini files
    public ObservableCollection<string> Categories { get; } = [];

    //first entry = no filter
    public string AllCategories { get; } = ResourceService.Get("St_TweaksAllCategories");

    // nullable, the ComboBox sets null when its list gets cleared
    [ObservableProperty] public partial string? CategoryFilter { get; set; } = "";
    [ObservableProperty] public partial bool OnlyOpen { get; set; }

    partial void OnCategoryFilterChanged(string? value) => Rebuild();
    partial void OnOnlyOpenChanged(bool value) => Rebuild();

    // --- selection -----------------------------------------------------------

    //row shown in the detail strip;null = strip hidden
    [ObservableProperty] public partial TweakRowViewModel? SelectedRow { get; set; }

    // NullToVisibilityConverter only works with strings
    public bool HasSelection => SelectedRow is not null;

    partial void OnSelectedRowChanged(TweakRowViewModel? value) => OnPropertyChanged(nameof(HasSelection));

    // the ticks, not the highlighted row. "12 of 80 selected", the menu on it lives in the status bar
    public string SelectionText => ResourceService.Fmt("St_StatusSelected", _all.Count(r => r.IsSelected), _all.Count);

    // applied ones stay out, a tick there resets them. then show what got ticked, not a wall of greyed rows
    [RelayCommand]
    private void SelectAll()
    {
        foreach (var row in Rows) row.IsSelected = row.IsOpen;
        OnlyOpen = true;
    }

    [RelayCommand]
    private void SelectNone()
    {
        foreach (var row in Rows) row.IsSelected = false;
    }

    // --- outcome of the last run ---------------------------------------------

    [ObservableProperty] public partial bool InfoOpen { get; set; }
    [ObservableProperty] public partial string InfoTitle { get; set; } = "";
    [ObservableProperty] public partial string InfoMessage { get; set; } = "";
    [ObservableProperty] public partial InfoBarSeverity InfoSeverity { get; set; } = InfoBarSeverity.Informational;

    //a rule wants explorer restarted, show the button
    [ObservableProperty] public partial bool NeedsExplorerRestart { get; set; }

    //restarts explorer so the new values get read
    [RelayCommand]
    private void RestartExplorer()
    {
        WindowsActions.RestartExplorer();
        NeedsExplorerRestart = false;
        InfoOpen = false;
    }

    // --- scanning ------------------------------------------------------------

    //loads the rules and checks each one
    [RelayCommand]
    public async Task ScanAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        Progress = 0;

        // finally, or a throw leaves IsBusy stuck and the buttons dead
        try
        {
            var progress = new Progress<WorkProgress>(p =>
            {
                StatusText = p.Text;
                Progress = p.Total == 0 ? 0 : p.Completed * 100.0 / p.Total;
            });

            // background thread, UI stays responsive
            var findings = await Task.Run(() => Scanner.Scan(progress));

            _all = findings.Select(f => new TweakRowViewModel(f)).ToList();
            foreach (var row in _all)   // any tick, by hand or select all, and the count follows
                row.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(row.IsSelected)) OnPropertyChanged(nameof(SelectionText)); };
            OnPropertyChanged(nameof(SelectionText));
            RefreshCategories();
            Rebuild();

            StatusText = "";   // the count next to it says it already. this line is for progress and results
        }
        catch (Exception ex)
        {
            InfoSeverity = InfoBarSeverity.Error;
            InfoTitle = ResourceService.Get("St_TweaksScanFailed");
            InfoMessage = ex.Message;
            InfoOpen = true;
        }
        finally
        {
            Progress = 0;
            IsBusy = false;
        }
    }

    //categories from the ini files.
    //only cleared if they changed;Clear() makes the ComboBox set null and the filter would be lost
    private void RefreshCategories()
    {
        var wanted = new List<string> { AllCategories };
        wanted.AddRange(_all.Select(r => r.Category).Where(c => c.Length > 0).Distinct().Order());
        if (wanted.SequenceEqual(Categories)) return;

        var wasSelected = CategoryFilter ?? "";
        Categories.Clear();
        foreach (var name in wanted) Categories.Add(name);
        CategoryFilter = wanted.Contains(wasSelected) ? wasSelected : AllCategories;
    }

    // --- applying ------------------------------------------------------------

    private bool CanApply => !IsBusy;

    //applies the ticked rules, already applied ones get reset
    [RelayCommand(CanExecute = nameof(CanApply))]
    public Task ApplyAsync() => RunAsync(_all.Select(row => row.Finding).ToList());

    //one rule from the context menu;the tick is restored afterwards
    public async Task ApplyOneAsync(TweakRowViewModel row)
    {
        var finding = row.Finding;
        var wasWanted = finding.Wanted;
        finding.Wanted = true;
        try { await RunAsync([finding]); }
        finally { finding.Wanted = wasWanted && !finding.Done; row.Refresh(); }
    }

    // used by both apply all and apply one;finally same as in ScanAsync
    private async Task RunAsync(List<Finding> findings)
    {
        if (IsBusy) return;
        IsBusy = true;
        Progress = 0;

        try
        {
            var progress = new Progress<WorkProgress>(p =>
            {
                StatusText = p.Text;
                Progress = p.Total == 0 ? 0 : p.Completed * 100.0 / p.Total;
            });

            var report = await Task.Run(() => Applier.Apply(findings, progress));

            foreach (var row in _all) row.Refresh();

            StatusText = report.Failed.Count == 0
                ? ResourceService.Fmt("St_TweaksApplied", report.Fixed, report.Reset)
                : ResourceService.Fmt("St_TweaksPartly", report.Fixed, report.Reset, report.Failed.Count);

            Announce(report);
            Rebuild();            // "only open" hides what the run just applied
        }
        catch (Exception ex)
        {
            InfoSeverity = InfoBarSeverity.Error;
            InfoTitle = ResourceService.Get("St_TweaksScanFailed");
            InfoMessage = ex.Message;
            InfoOpen = true;
        }
        finally
        {
            Progress = 0;
            IsBusy = false;
        }
    }

    //report -> infobar: admin missing, restart needed, failed rules
    private void Announce(Report report)
    {
        NeedsExplorerRestart = report.Restart.Contains("explorer");
        var parts = new List<string>();

        if (report.NeedsAdmin) parts.Add(ResourceService.Get("St_TweaksNeedAdmin"));
        if (report.Restart.Contains("system")) parts.Add(ResourceService.Get("St_TweaksNeedReboot"));
        if (NeedsExplorerRestart) parts.Add(ResourceService.Get("St_TweaksNeedExplorer"));
        if (report.Failed.Count > 0)
            parts.Add(ResourceService.Fmt("St_TweaksFailedList", string.Join(", ", report.Failed.Take(5))));

        InfoSeverity = report.NeedsAdmin || report.Failed.Count > 0
            ? InfoBarSeverity.Warning
            : InfoBarSeverity.Success;

        InfoTitle = ResourceService.Fmt("St_TweaksApplied", report.Fixed, report.Reset);
        InfoMessage = string.Join("  ", parts);
        InfoOpen = parts.Count > 0 || report.Fixed + report.Reset > 0;
    }

    // --- list ----------------------------------------------------------------

    // ~100 rows, just rebuild the list;all three filters have to match
    private void Rebuild()
    {
        var needle = SearchText.Trim();
        var category = CategoryFilter ?? "";
        bool byCategory = category.Length > 0 && category != AllCategories;

        var visible = _all.Where(row =>
            (!OnlyOpen || !row.IsApplied)
            && (!byCategory || row.Category == category)
            && (needle.Length == 0
                || row.Title.Contains(needle, StringComparison.OrdinalIgnoreCase)
                || row.Category.Contains(needle, StringComparison.OrdinalIgnoreCase)
                || row.Description.Contains(needle, StringComparison.OrdinalIgnoreCase)));

        Rows.Clear();
        foreach (var row in visible) Rows.Add(row);
        OnPropertyChanged(nameof(IsEmpty));
    }
}
