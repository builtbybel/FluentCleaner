using FluentCleaner.Plugins.Apps;
using FluentCleaner.Plugins.Cookies;
using FluentCleaner.Plugins.Custom;
using FluentCleaner.Plugins.Terminal;
using FluentCleaner.Plugins.Tweaks;
using FluentCleaner.Views;

namespace FluentCleaner.Services;

// Everything the "+" menu can open: the core (cleaner, settings) and the plugins in Plugins/,
// plus which plugins the user switched off (Settings > Plugins). the only place that knows them.
// a switched-off plugin is never built: its page only exists once its tab opens.
// new plugin = one line in All, the menu and the Settings page pick it up
public static class PluginCatalog
{
    // glyph and label are shared by the tab, the "+" menu and the Settings page.
    // Optional = false: always there, no switch (the cleaner, settings)
    public sealed record PageKind(Type PageType, string Glyph, string LabelKey, string Fallback,
                                  string? Image = null, bool Optional = true);

    private const string AppIcon = "ms-appx:///Assets/AppIcon.ico";

    public static readonly PageKind[] All =
    [
        new(typeof(CleanerPage),  "", "NavCleaner/Content",  "Cleaner", AppIcon, Optional: false),
        new(typeof(TweaksPage),   "", "NavTweaks/Content",   "Tweaks"),
        new(typeof(AppsPage),     "", "NavApps/Content",     "Apps"),
        new(typeof(CookiesPage),  "", "SettingsNavCookies/Content", "Cookies"),
        new(typeof(TerminalPage), "", "NavTerminal/Content", "Terminal"),
        new(typeof(CustomPage),   "", "NavCustom/Content",   "Custom"),
    ];

    public static readonly PageKind Settings =
        new(typeof(SettingsPage), "", "SettingsTitle/Text", "Settings", Optional: false);

    public static PageKind Cleaner => All[0];

    // key <-> page, for TabSession. rule lab tabs aren't listed, so they never get restored
    public static PageKind? Find(string key) => All.Append(Settings).FirstOrDefault(k => k.Fallback == key);
    public static PageKind? KindOf(Type pageType) => All.Append(Settings).FirstOrDefault(k => k.PageType == pageType);

    // what the "+" menu shows
    public static IEnumerable<PageKind> Visible => All.Where(IsOn);

    // the Fallback doubles as the saved key, it never gets translated
    public static bool IsOn(PageKind kind) =>
        !kind.Optional || !AppSettings.Instance.HiddenPlugins.Contains(kind.Fallback);

    public static void Set(PageKind kind, bool on)
    {
        var hidden = AppSettings.Instance.HiddenPlugins;
        if (on) hidden.Remove(kind.Fallback); else hidden.Add(kind.Fallback);
        AppSettings.Instance.Save();
    }

    // one line under the name in Settings > Plugins, string key "PluginDesc" + Fallback
    public static string Description(PageKind kind)
    {
        var key = "PluginDesc" + kind.Fallback;
        var text = ResourceService.Get(key);
        return text == key ? "" : text;
    }

    public static string Label(PageKind kind)
    {
        if (kind.LabelKey.Length == 0) return kind.Fallback;   // OpenTab passes its header as is
        var text = ResourceService.Get(kind.LabelKey);
        return text == kind.LabelKey ? kind.Fallback : text;
    }
}
