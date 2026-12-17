using FluentCleaner.Models;

namespace FluentCleaner.Services;

internal static class CleanerWarnings
{
    private static readonly LocalizedRuleText Translations =
        new(language => AppPaths.Resolve(Path.Combine("Strings", "CleanerWarnings", language + ".ini")));

    public static string? Localize(CleanerEntry entry) => entry.Warning is { } warning && !entry.IsCustom
        ? Translations.Get("Text", "Warning: " + warning, warning)
        : entry.Warning;
}
