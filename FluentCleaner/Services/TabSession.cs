using PageKind = FluentCleaner.Services.PluginCatalog.PageKind;

namespace FluentCleaner.Services;

// What opens on start: just the cleaner, or last time's tabs (Settings > General > Restore tabs).
// knows no TabView: MainWindow hands over the open pages on close and adds what comes back on start
public static class TabSession
{
    public static void Save(IEnumerable<Type> openPages)
    {
        var settings = AppSettings.Instance;
        settings.OpenTabs = settings.RestoreTabs
            ? openPages.Select(PluginCatalog.KindOf).OfType<PageKind>().Select(k => k.Fallback).ToList()
            : [];
        settings.Save();
    }

    public static IEnumerable<PageKind> ToRestore()
    {
        //the cleaner always comes first, it's the tab without an X
        yield return PluginCatalog.Cleaner;
        if (!AppSettings.Instance.RestoreTabs) yield break;

        bool cleanerDone = false;
        foreach (var key in AppSettings.Instance.OpenTabs)
        {
            if (PluginCatalog.Find(key) is not { } kind || !PluginCatalog.IsOn(kind)) continue;   //gone or switched off
            if (kind == PluginCatalog.Cleaner && !cleanerDone) { cleanerDone = true; continue; }  //that one's open already
            yield return kind;
        }
    }
}
