using FluentCleaner.Models;
using FluentCleaner.Services;

namespace FluentCleaner.ViewModels;

//The rows on the right side of the Cleaner page: one per scanned entry, and the paths of the open one
public record ScanResultLine(string RuleName, int FileCount, int RegCount, string Size, ScanResult? Result = null)
{
    public string AppName => Result is null ? RuleName : CleanerRuleLabels.Name(Result.Entry);
    //Its category's icon, so the list shows at a glance where the space comes from
    private string Category => Result is null ? "" : CategoryResolver.TryMapLangSecRef(Result.Entry).Name;
    public string Glyph => CleanerCategoryViewModel.GlyphFor(Category);

    // "3988 files | 2 registry"
    public string CountSummary
    {
        get
        {
            var parts = new List<string>();
            if (FileCount > 0) parts.Add(ResourceService.Fmt("ResultCount", FileCount, ResourceService.Get("SuffixFiles")));
            if (RegCount  > 0) parts.Add(ResourceService.Fmt("ResultCount", RegCount, ResourceService.Get("SuffixRegistry")));
            return string.Join(" · ", parts);
        }
    }

    // Compact single-line used in the detail panel header
    public string Summary => FileCount > 0 || RegCount > 0
        ? $"{FileCount} {ResourceService.Get("SuffixFilesSingular")}, {RegCount} {ResourceService.Get("SuffixRegistryItems")}  {Size}"
        : ResourceService.Get("LabelCleaningComplete");
}

public record DetailLine(string Text, bool IsHeader)
{
    public bool IsNotHeader => !IsHeader;
    public bool IsRegistry  => Text.StartsWith("HK", StringComparison.OrdinalIgnoreCase);
    public bool IsFile      => !IsRegistry;

    // "C:\dir\file.txt" >> file.txt + C:\dir;registry "Key → Value" >> Value + Key
    public string Name   => Split.Name;
    public string Folder => Split.Folder;

    private (string Name, string Folder) Split
    {
        get
        {
            var arrow = Text.IndexOf(" → ", StringComparison.Ordinal);
            if (arrow >= 0) return (Text[(arrow + 3)..], Text[..arrow]);
            var slash = Text.LastIndexOf('\\');
            return slash < 0 ? (Text, "") : (Text[(slash + 1)..], Text[..slash]);
        }
    }
}
