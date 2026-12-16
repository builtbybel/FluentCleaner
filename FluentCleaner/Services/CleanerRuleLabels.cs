using FluentCleaner.Models;

namespace FluentCleaner.Services;

internal static class CleanerRuleLabels
{
    private static readonly LocalizedRuleText Translations =
        new(language => AppPaths.Resolve(Path.Combine("Strings", "CleanerRules", language + ".ini")));

    public static string Name(CleanerEntry entry, bool shortName = false)
    {
        var category = CategoryResolver.TryMapLangSecRef(entry).Name;
        var prefix = category + " ";
        var suffix = entry.Name.Length > prefix.Length &&
                     entry.Name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
            ? entry.Name[prefix.Length..]
            : null;

        var fallback = shortName ? suffix ?? entry.Name : entry.Name;
        if (entry.IsCustom) return fallback;

        var exact = Translations.Get("Name", entry.Name, "");
        if (exact.Length > 0) return exact;

        if (suffix is null) return fallback;
        var common = Translations.Get("Name", "Browser: " + suffix, "");
        return common.Length == 0 ? fallback : shortName ? common : $"{category} — {common}";
    }

    public static string? Warning(CleanerEntry entry) => entry.Warning is { } warning && !entry.IsCustom
        ? Translations.Get("Text", "Warning: " + warning, warning)
        : entry.Warning;
}
