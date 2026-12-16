using FluentCleaner.Models;
using FluentCleaner.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace FluentCleaner.ViewModels;

// One checkbox row in the left panel. Thin wrapper around CleanerEntry
// this is just enough state for the UI, nothing else
public partial class CleanerEntryViewModel : ObservableObject
{
    public CleanerEntry Entry { get; }

    [ObservableProperty] public partial bool   IsSelected { get; set; }
    [ObservableProperty] public partial string SizeText { get; set; } = "";

    public string  Name    => Entry.Name;
    public string DisplayName { get; }
    public string? Warning { get; }

    // Tree label only: under "Microsoft Edge", "Microsoft Edge Caches" reads as "Caches".
    // FluentSeeds and saved selections use the original rule name.
    public string ShortName { get; }
    public bool HasWarning => !string.IsNullOrWhiteSpace(Warning);

    // Right-click menu: with the name in it, you can see which entry it belongs to.
    // The short form, like the tree: the full names made the menu half a screen wide.
    public string AnalyzeText => ResourceService.Fmt("MenuAnalyzeNamed", ShortName);
    public string CleanText   => ResourceService.Fmt("MenuCleanNamed", ShortName);

    public CleanerEntryViewModel(CleanerEntry entry)
    {
        Entry      = entry;
        IsSelected = entry.Default;

        DisplayName = CleanerRuleLabels.Name(entry);
        ShortName = CleanerRuleLabels.Name(entry, shortName: true);
        Warning = CleanerRuleLabels.Warning(entry);
    }
}
