using FluentCleaner.Services;
using Microsoft.UI.Xaml.Controls;

namespace FluentCleaner.Views.Settings;

// Settings > Plugins: one switch per optional plugin, what's off stays out of the "+" menu.
// knows no plugin by name, everything comes from PluginCatalog
public sealed partial class PluginsSettingsPage : Page
{
    public List<PluginRow> Rows { get; } =
        PluginCatalog.All.Where(k => k.Optional).Select(k => new PluginRow(k)).ToList();

    public PluginsSettingsPage() => InitializeComponent();
}

// one card; the switch writes straight through to the catalog
public sealed class PluginRow(PluginCatalog.PageKind kind)
{
    public string Label { get; } = PluginCatalog.Label(kind);
    public string Description { get; } = PluginCatalog.Description(kind);
    public string Glyph => kind.Glyph;

    public bool IsOn
    {
        get => PluginCatalog.IsOn(kind);
        set => PluginCatalog.Set(kind, value);
    }
}
