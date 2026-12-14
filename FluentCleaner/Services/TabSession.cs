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

    //last time's order as it was, the cleaner included. gone or switched-off plugins drop out,
    //and if there's no cleaner in it, it goes first (it's the tab without an X ;))
    public static List<PageKind> ToRestore()
    {
        var settings = AppSettings.Instance;
        var kinds = settings.RestoreTabs
            ? settings.OpenTabs.Select(PluginCatalog.Find).OfType<PageKind>().Where(PluginCatalog.IsOn).ToList()
            : [];
        if (!kinds.Contains(PluginCatalog.Cleaner)) kinds.Insert(0, PluginCatalog.Cleaner);
        return kinds;
    }
}
