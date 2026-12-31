using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FluentCleaner.Services;
using Microsoft.UI;
using Microsoft.UI.Xaml.Media;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;

namespace FluentCleaner.ViewModels;

// one rule pack: a .ini the community writes, listed in rules/index.json on GitHub.
// installed = it sits in Custom\ like any own cleaner. nothing gets cleaned until someone ticks it
public partial class RulePack : ObservableObject
{
    private const string GitHub = "https://raw.githubusercontent.com/builtbybel/FluentCleaner/master/rules/";
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(30) };   // one for all packs

    private readonly string _file, _icon, _color;
    private readonly Action _changed;   // the cleaner reloads
    private bool _targetsRead;

    public string Name { get; }
    public string Description { get; }
    public string Author { get; }
    public string Category { get; }   // windows, apps, browsers, development, games. anything else only shows under all

    private RulePack(JsonElement e, Action changed)
    {
        Name = Str(e, "name"); Description = Str(e, "description"); Author = Str(e, "author"); Category = Str(e, "category").ToLowerInvariant();
        _file = Path.GetFileName(Str(e, "file")); _icon = Str(e, "icon"); _color = Str(e, "color").TrimStart('#');
        _changed = changed;
        IsInstalled = InstalledPath is not null;
    }

    // the whole list. a name with \ or .. could write outside Custom\, those packs just don't show up
    public static async Task<List<RulePack>> LoadAsync(Action changed)
    {
        using var doc = JsonDocument.Parse(await ReadAsync("index.json"));
        List<RulePack> packs = [.. doc.RootElement.GetProperty("packs").EnumerateArray().Select(e => new RulePack(e, changed))
            .Where(p => p.Name.Length > 0 && p._file.EndsWith(".ini", StringComparison.OrdinalIgnoreCase)
                        && p.Name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 && !p.Name.Contains(".."))];

        // installed but changed on GitHub since: Update button. can't read it = no button, that's all
        foreach (var p in packs.Where(p => p.IsInstalled))
            try { p.IsOutdated = Plain(await File.ReadAllTextAsync(p.InstalledPath!)) != Plain(await ReadAsync(p._file)); } catch { }
        return packs;
    }

    // Save writes CRLF, GitHub hands out LF. only the rules count
    private static string Plain(string s) => s.TrimStart('\uFEFF').Replace("\r\n", "\n").Replace('\r', '\n').Trim();

    // --- how it looks ---------------------------------------------------------

    public string AuthorText => ResourceService.Fmt("LblPackBy", Author);
    public string RemoveText => ResourceService.Get("LblRemovePack");
    public bool IsOfficial => Author.Equals("builtbybel", StringComparison.OrdinalIgnoreCase);

    // "E74D" in the json. broom when it's missing or junk
    public string Glyph => int.TryParse(_icon, NumberStyles.HexNumber, null, out var c) && c is > 0xE000 and < 0xF900 ? char.ConvertFromUtf32(c) : "";

    // the tile color, violet when there's none
    public Brush Tile => new SolidColorBrush(_color.Length == 6 && uint.TryParse(_color, NumberStyles.HexNumber, null, out var v)
        ? ColorHelper.FromArgb(255, (byte)(v >> 16), (byte)(v >> 8), (byte)v)
        : ColorHelper.FromArgb(255, 0x8B, 0x5C, 0xF6));

    [ObservableProperty] public partial bool   IsInstalled { get; set; }
    [ObservableProperty] public partial bool   IsNotInstalled { get; set; } = true;
    [ObservableProperty] public partial bool   IsOutdated { get; set; }
    [ObservableProperty] public partial bool   IsExpanded { get; set; }
    [ObservableProperty] public partial string Targets { get; set; } = "";

    partial void OnIsInstalledChanged(bool value) => IsNotInstalled = !value;

    // the Custom tab or another cleaner tab may have removed or added it since the list loaded
    public void Recheck() { IsInstalled = InstalledPath is not null; IsOutdated &= IsInstalled; }

    // --- what you can do with it ----------------------------------------------

    // installing again = update, and it stays on or off like it was. the button waits while it runs
    [RelayCommand]
    private async Task InstallAsync()
    {
        try { CustomEntryService.Save(InstalledPath, Name, await ReadAsync(_file)); IsInstalled = true; IsOutdated = false; _targetsRead = false; _changed(); }
        catch (Exception ex) { ShowError(ex); }
    }

    [RelayCommand]
    private void Remove()
    {
        try { if (InstalledPath is { } path) File.Delete(path); IsInstalled = false; _changed(); }
        catch (Exception ex) { ShowError(ex); }
    }

    // click it, see what it cleans. the lines straight from the file, not the description: [Name] and what it
    // deletes or keeps. Section, Default and Detect stay out, they don't touch anything
    public async Task ToggleTargetsAsync()
    {
        IsExpanded = !IsExpanded;
        if (!IsExpanded || _targetsRead) return;
        try
        {
            var ini = InstalledPath is { } path ? await File.ReadAllTextAsync(path) : await ReadAsync(_file);
            Targets = string.Join("\n", ini.Split('\n').Select(l => l.Trim()).Where(l => l.StartsWith('[')
                    || l.StartsWith("FileKey", StringComparison.OrdinalIgnoreCase) || l.StartsWith("RegKey", StringComparison.OrdinalIgnoreCase)
                    || l.StartsWith("ExcludeKey", StringComparison.OrdinalIgnoreCase)))
                .Replace("\n[", "\n\n[");   // a gap between entries, like in the file
            _targetsRead = true;
        }
        catch (Exception ex) { Targets = ex.Message; }
    }

    // right under the pack, where you clicked
    private void ShowError(Exception ex) { Targets = ex.Message; _targetsRead = false; IsExpanded = true; }

    // --- where it lives -------------------------------------------------------

    // on or off, it's the file in Custom\ with the pack's name
    private string? InstalledPath => CustomEntryService.ListFiles()
        .FirstOrDefault(f => CustomEntryService.NameOf(f).Equals(Name, StringComparison.OrdinalIgnoreCase));

    // settings.json can point somewhere else, a folder works too. for testing your own packs before a PR
    private static string Source => AppSettings.Instance.RulePacksUrl is { Length: > 0 } s ? s.TrimEnd('/', '\\') + "/" : GitHub;

    private static async Task<string> ReadAsync(string file)
    {
        if (!Source.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            return await File.ReadAllTextAsync(Path.Combine(Source, file));
        return await Http.GetStringAsync(Source + Uri.EscapeDataString(file));
    }

    private static string Str(JsonElement e, string key) => e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString()!.Trim() : "";
}
