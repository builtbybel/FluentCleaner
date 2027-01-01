using FluentCleaner.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Net.Http;

namespace FluentCleaner.ViewModels;

// the databases, all of them: what loads, how old, the downloads. and the rule packs, further down.
// one per cleaner tab: the "Database" link in its footer and DatabasesDialog behind it
public partial class DatabasesViewModel : ObservableObject
{
    private const string Winapp2Url = "https://raw.githubusercontent.com/builtbybel/FluentCleaner/main/Winapp2.ini";
    private const string Winapp3Url = "https://raw.githubusercontent.com/MoscaDotTo/Winapp2/master/Winapp3/Winapp3.ini";
    private const string Winsys2Url = "https://raw.githubusercontent.com/builtbybel/FluentCleaner/main/Winsys2.ini";

    // read from Resolve, downloads go to Writable (both next to the exe in the ZIP)
    private static string Winapp2LocalPath => AppPaths.Resolve("Winapp2.ini");
    private static string Winapp3LocalPath => AppPaths.Resolve("Winapp3.ini");
    private static string Winsys2LocalPath => AppPaths.Resolve("Winsys2.ini");

    // something changed what the cleaner should load. it reloads, no restart
    public event Action? Changed;

    // Database toggles
    [ObservableProperty] public partial bool   EnableWinapp2 { get; set; } = true;
    [ObservableProperty] public partial bool   EnableWinapp3 { get; set; }
    [ObservableProperty] public partial bool   Winapp3Available { get; set; }    // Winapp3.ini exists on disk
    [ObservableProperty] public partial bool   Winapp3NotAvailable { get; set; } // inverse; drives the Download button
    [ObservableProperty] public partial bool   EnableWinsys2 { get; set; } = true;
    [ObservableProperty] public partial bool   Winsys2Available { get; set; }    // same pair for Winsys2.ini
    [ObservableProperty] public partial bool   Winsys2NotAvailable { get; set; }
    [ObservableProperty] public partial bool   IsCustomSource { get; set; }      // custom path row has a saved value

    // File-info strings shown below each database row
    [ObservableProperty] public partial string Winapp2Info { get; set; } = "";
    [ObservableProperty] public partial string Winapp3Info { get; set; } = "";
    [ObservableProperty] public partial string Winsys2Info { get; set; } = "";

    // orange dot next to "Database": Winapp2 on and older than 14 days. says "update me" before anyone clicks.
    // 14, not 7: new rules come every few days, but there are quiet weeks too, and a dot that cries wolf gets ignored
    [ObservableProperty] public partial bool   IsOutdated { get; set; }

    // own file: "MyRules.ini • 52 entries • …", or the hint while there's none
    [ObservableProperty] public partial string CustomInfo { get; set; } = "";

    [ObservableProperty] public partial string StatusText { get; set; } = "";
    [ObservableProperty] public partial bool   IsBusy { get; set; }             // single ring for all downloads

    private bool _refreshing;

    // reads what AppSettings has right now. fresh = the window opens, the packs get asked again
    public void Refresh(bool fresh = false)
    {
        var s = AppSettings.Instance;
        _refreshing = true;
        EnableWinapp2       = s.EnableWinapp2;
        EnableWinapp3       = s.EnableWinapp3;
        Winapp3Available    = File.Exists(Winapp3LocalPath);
        Winapp3NotAvailable = !Winapp3Available;
        EnableWinsys2       = s.EnableWinsys2;
        Winsys2Available    = File.Exists(Winsys2LocalPath);
        Winsys2NotAvailable = !Winsys2Available;
        IsCustomSource      = !string.IsNullOrWhiteSpace(s.CustomWinapp2Path);
        _refreshing = false;
        RefreshFileInfo();
        if (fresh) _allPacks = []; else foreach (var pack in _allPacks) pack.Recheck();
        CountPacks();
    }

    // --- Toggles --------------------------------------------------------------

    partial void OnEnableWinapp2Changed(bool value)
    {
        if (_refreshing) return;
        AppSettings.Instance.EnableWinapp2 = value;
        AppSettings.Instance.Save();
        RefreshFileInfo();
        Changed?.Invoke();
    }

    partial void OnEnableWinapp3Changed(bool value)
    {
        if (_refreshing) return;
        AppSettings.Instance.EnableWinapp3 = value;
        AppSettings.Instance.Save();
        StatusText = value && !File.Exists(Winapp3LocalPath)
            ? ResourceService.Get("St_Winapp3NotDownloaded")
            : "";
        RefreshFileInfo();
        Changed?.Invoke();
    }

    partial void OnEnableWinsys2Changed(bool value)
    {
        if (_refreshing) return;
        AppSettings.Instance.EnableWinsys2 = value;
        AppSettings.Instance.Save();
        Changed?.Invoke();
    }

    partial void OnIsBusyChanged(bool value)
    {
        DownloadWinapp2Command.NotifyCanExecuteChanged();
        DownloadWinapp3Command.NotifyCanExecuteChanged();
        DownloadWinsys2Command.NotifyCanExecuteChanged();
    }

    // --- Custom database ------------------------------------------------------

    // picked in Browse. no typing in the flyout, settings.json still takes a path (with %vars%) for the nerds
    public void UseCustomFile(string path)
    {
        if (!File.Exists(path)) { StatusText = ResourceService.Fmt("St_FileNotFound", path); return; }

        AppSettings.Instance.CustomWinapp2Path = path;
        AppSettings.Instance.Save();
        IsCustomSource = true;
        StatusText = ResourceService.Get("St_CustomPathSaved");
        RefreshFileInfo();
        Changed?.Invoke();
    }

    [RelayCommand]
    private void RemoveCustomPath()
    {
        AppSettings.Instance.CustomWinapp2Path = null;
        AppSettings.Instance.Save();
        IsCustomSource = false;
        StatusText = "";
        RefreshFileInfo();
        Changed?.Invoke();
    }

    // --- Downloads ------------------------------------------------------------

    [RelayCommand(CanExecute = nameof(CanDownload))]
    private async Task DownloadWinapp2Async()
    {
        if (await DownloadFileAsync(Winapp2Url, AppPaths.Writable("Winapp2.ini"), "Winapp2"))
            Done();
    }

    [RelayCommand(CanExecute = nameof(CanDownload))]
    private async Task DownloadWinapp3Async()
    {
        if (await DownloadFileAsync(Winapp3Url, AppPaths.Writable("Winapp3.ini"), "Winapp3"))
        {
            AppSettings.Instance.EnableWinapp3 = true;
            AppSettings.Instance.Save();
            Done();
        }
    }

    // Windows' own Disk Cleanup handlers. download = switched on, same deal as Winapp3
    [RelayCommand(CanExecute = nameof(CanDownload))]
    private async Task DownloadWinsys2Async()
    {
        if (await DownloadFileAsync(Winsys2Url, AppPaths.Writable("Winsys2.ini"), "Winsys2"))
        {
            AppSettings.Instance.EnableWinsys2 = true;
            AppSettings.Instance.Save();
            Done();
        }
    }

    private bool CanDownload() => !IsBusy;

    private void Done()
    {
        Refresh();
        Changed?.Invoke();
    }

    // Returns true on success, false on failure (error already written to StatusText).
    private async Task<bool> DownloadFileAsync(string url, string destination, string label)
    {
        IsBusy = true;
        StatusText = ResourceService.Fmt("St_Downloading", label);
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
            var content = await http.GetStringAsync(url);
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);   // Store: data folder may not exist yet
            await File.WriteAllTextAsync(destination, content);
            StatusText = ResourceService.Fmt("St_Downloaded", label, content.Length / 1024);
            return true;
        }
        catch (Exception ex) { StatusText = ResourceService.Fmt("St_DownloadFailed", ex.Message); return false; }
        finally              { IsBusy = false; }
    }

    // --- Rule packs -------------------------------------------------------------

    // the packs install and remove themselves (RulePack). this holds all of them and shows the ones
    // that fit the nav entry (all, installed, updates or a category) and the search
    private List<RulePack> _allPacks = [];
    private string _packView = "all", _packSearch = "";
    public System.Collections.ObjectModel.ObservableCollection<RulePack> Packs { get; } = [];
    [ObservableProperty] public partial string PacksStatus { get; set; } = "";
    [ObservableProperty] public partial bool   PacksLoading { get; set; }
    [ObservableProperty] public partial string InstalledCount { get; set; } = "";   // the little numbers in the nav, empty at 0
    [ObservableProperty] public partial string UpdatesCount { get; set; } = "";

    // once per tab, the list doesn't change while you look at it
    public async Task LoadPacksAsync()
    {
        if (_allPacks.Count > 0 || PacksLoading) return;
        PacksLoading = true;
        PacksStatus = "";
        try
        {
            _allPacks = await RulePack.LoadAsync(() => { CountPacks(); Changed?.Invoke(); });
            CountPacks();
            ShowPacks();
        }
        catch (Exception ex) { PacksStatus = ResourceService.Fmt("St_PacksFailed", ex.Message); }
        finally { PacksLoading = false; }
    }

    // just a filter over what's loaded. null keeps what was picked before
    public void ShowPacks(string? view = null, string? search = null)
    {
        _packView = view ?? _packView; _packSearch = (search ?? _packSearch).Trim();
        if (_allPacks.Count == 0) return;
        Packs.Clear();
        foreach (var p in _allPacks.Where(p => (_packView switch { "all" => true, "installed" => p.IsInstalled, "updates" => p.IsOutdated, _ => p.Category == _packView })
                     && (_packSearch.Length == 0 || $"{p.Name} {p.Description} {p.Author}".Contains(_packSearch, StringComparison.CurrentCultureIgnoreCase))))
            Packs.Add(p);
        PacksStatus = Packs.Count == _allPacks.Count ? ResourceService.Fmt("St_PacksCount", Packs.Count)
                                                     : ResourceService.Fmt("St_PacksShown", Packs.Count, _allPacks.Count);
    }

    private void CountPacks()
    {
        int installed = _allPacks.Count(p => p.IsInstalled), updates = _allPacks.Count(p => p.IsOutdated);
        InstalledCount = installed > 0 ? installed.ToString() : "";
        UpdatesCount   = updates > 0 ? updates.ToString() : "";
    }

    // --- File info helpers ----------------------------------------------------

    private void RefreshFileInfo()
    {
        Winapp2Info = BuildFileInfo(Winapp2LocalPath);
        Winapp3Info = BuildFileInfo(Winapp3LocalPath);
        Winsys2Info = BuildFileInfo(Winsys2LocalPath);
        var custom  = AppSettings.Instance.CustomWinapp2Path;
        CustomInfo  = string.IsNullOrWhiteSpace(custom)
                      ? ResourceService.Get("TxtCustomPath/PlaceholderText")
                      : $"{Path.GetFileName(custom)}  •  {BuildFileInfo(custom)}";
        IsOutdated  = EnableWinapp2 && File.Exists(Winapp2LocalPath)
                      && File.GetLastWriteTime(Winapp2LocalPath) < DateTime.Now.AddDays(-14);   // file date = last download, close enough
    }

    private static string BuildFileInfo(string path)
    {
        try
        {
            if (!File.Exists(path)) return ResourceService.Get("St_FileInfoNotDownloaded");
            var fi    = new FileInfo(path);
            var lines = File.ReadLines(path).Count(l => l.StartsWith('[') && !l.StartsWith("[Winapp2"));
            return ResourceService.Fmt("St_FileInfo", lines, fi.Length / 1024, fi.LastWriteTime.ToString("yyyy-MM-dd"));
        }
        catch { return ""; }
    }
}
