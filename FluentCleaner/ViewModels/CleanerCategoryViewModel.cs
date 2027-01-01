using CommunityToolkit.Mvvm.ComponentModel;
using FluentCleaner.Services;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace FluentCleaner.ViewModels;

// Groups a bunch of entries under a shared label (e.g. "Google Chrome").
// Select/deselect all lives here because it only touches its own entries.
// Analyze/clean are handled by the page VM; see CleanerPage.xaml.cs.
public partial class CleanerCategoryViewModel : ObservableObject
{
    public string Name { get; }
    public ObservableCollection<CleanerEntryViewModel> Entries { get; } = new();

    [ObservableProperty] public partial bool IsExpanded { get; set; } = false;

    [RelayCommand] private void Toggle() => IsExpanded = !IsExpanded;                                         // the category row in the tree

    [RelayCommand] private void SelectAll() => Entries.ToList().ForEach(e => e.IsSelected = true);           // check every entry in this category

    [RelayCommand] private void SelectNone() => Entries.ToList().ForEach(e => e.IsSelected = false);          // uncheck every entry in this category

    [RelayCommand] private void SelectDefaults() => Entries.ToList().ForEach(e => e.IsSelected = e.Entry.Default); // restore the Default=True/False values from the database

    public CleanerCategoryViewModel(string name) => Name = name;

    // What the tree shows. Generic categories are localised by convention ("Utilities" ->
    // Cat_Utilities); brand names like Firefox or Adobe have no key, and ResourceService.Get
    // hands the key back on a miss, which is the signal to keep the raw name.
    public string DisplayName
    {
        get
        {
            var key = "Cat_" + new string(Name.Where(char.IsLetterOrDigit).ToArray());   // "Storage (by Windows)" -> Cat_StoragebyWindows
            var text = ResourceService.Get(key);
            return text == key ? Name : text;
        }
    }

    // Right-click menu, same as on an entry.
    public string AnalyzeText => ResourceService.Fmt("MenuAnalyzeNamed", DisplayName);
    public string CleanText   => ResourceService.Fmt("MenuCleanNamed", DisplayName);

    // --- Tree icon -----------------------------------------------------------

    // fluent system icons, a 13 KB cut in assets\FluentIcons.otf. every icon has four code points:
    // +0 the line one, +2 the colour one. anything missing gets the folder = custom or unknown category
    private static readonly Dictionary<string, int> Icons = new()
    {
        ["Developer Tools"]        = 0xF0178,   // code
        ["Microsoft Edge"]         = 0xF0254,   // globe
        ["Internet"]               = 0xF0170,   // cloud
        ["Applications"]           = 0xF0030,
        ["Multimedia"]             = 0xF04D4,   // video
        ["Utilities"]              = 0xF0CB8,   // wrench
        ["Storage (by Windows)"]   = 0xF071C,   // pie, like Settings > Storage
        ["Windows"]                = 0xF0298,   // laptop
        ["Mozilla Firefox"]        = 0xF0254,
        ["Opera"]                  = 0xF0254,
        ["Opera GX"]               = 0xF0254,
        ["Safari"]                 = 0xF0254,
        ["Google Chrome"]          = 0xF0254,
        ["Vivaldi"]                = 0xF0254,
        ["Arc"]                    = 0xF0254,
        ["Brave"]                  = 0xF041C,   // shield
        ["Avast Secure Browser"]   = 0xF041C,
        ["AVG Secure Browser"]     = 0xF041C,
        ["Norton Secure Browser"]  = 0xF041C,
        ["Avira Secure Browser"]   = 0xF041C,
        ["Microsoft Store"]        = 0xF2908,   // shop
        ["Spotify"]                = 0xF0260,   // headphones
        ["iTunes"]                 = 0xF0260,
        ["WhatsApp"]               = 0xF2910,   // chat
        ["Adobe"]                  = 0xF0888,   // paint brush
        ["Games"]                  = 0xF04CC,   // trophy
    };

    private const int Folder = 0xF2244;

    // static, so a result row after Analyze gets the same icon as its category in the tree
    public static string GlyphFor(string category) => char.ConvertFromUtf32(Icons.GetValueOrDefault(category, Folder));

    public string Glyph => GlyphFor(Name);
    // colour only in the tree, the results list stays grey. 50 colourful icons in a row looked like a candy shop
    public string ColorGlyph => char.ConvertFromUtf32(Icons.GetValueOrDefault(Name, Folder) + 2);
}