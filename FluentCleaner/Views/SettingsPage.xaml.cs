using FluentCleaner.Services;
using FluentCleaner.ViewModels;
using FluentCleaner.Views.Settings;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;

namespace FluentCleaner.Views;

// Settings shell: section list left, one page per section right (Views/Settings).
// new section = new page + one line in Sections + one ListViewItem
public sealed partial class SettingsPage : Page
{
    private static readonly Dictionary<string, Type> Sections = new()
    {
        ["General"]    = typeof(GeneralSettingsPage),
        ["Exclusions"] = typeof(ExclusionsSettingsPage),
        ["Tasks"]      = typeof(TasksSettingsPage),
        ["History"]    = typeof(HistorySettingsPage),
        ["AI"]         = typeof(AiSettingsPage),
        ["Scheduler"]  = typeof(SchedulerSettingsPage),
        ["Plugins"]    = typeof(PluginsSettingsPage),
        ["About"]      = typeof(AboutSettingsPage),
    };

    // a glyph in front of each section, like Windows' own settings (Segoe Fluent Icons)
    private static readonly Dictionary<string, string> Glyphs = new()
    {
        ["General"] = "", ["Exclusions"] = "", ["Tasks"] = "", ["History"] = "",
        ["AI"] = "", ["Scheduler"] = "", ["Plugins"] = "", ["About"] = "",
    };

    // one ViewModel for all section pages, handed over on navigation
    public SettingsPageViewModel ViewModel { get; } = new();

    public SettingsPage()
    {
        InitializeComponent();
        SupportButton.Content = ResourceService.Get("AppMenuDonate/Text");   // "Support the project", already translated

        // x:Uid already put the translated name in, the glyph just goes in front of it
        foreach (var item in SettingsNav.Items.OfType<ListViewItem>())
            if (item is { Tag: string tag, Content: string name } && Glyphs.TryGetValue(tag, out var glyph))
                item.Content = new StackPanel
                {
                    Orientation = Orientation.Horizontal, Spacing = 10,
                    Children = { new FontIcon { Glyph = glyph, FontSize = 16, Opacity = 0.6 }, new TextBlock { Text = name } }
                };

        SettingsNav.SelectedIndex = 0;   // opens General

        // every time the tab shows: re-read settings.json (a right-click exclusion may have changed it)
        Loaded += (_, _) => ViewModel.Refresh();
    }

    private void SettingsNav_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (SettingsNav.SelectedItem is not ListViewItem { Tag: string tag } || !Sections.TryGetValue(tag, out var page)) return;
        SectionFrame.Navigate(page, ViewModel, new SuppressNavigationTransitionInfo());
    }

    // jump straight to one section ("Exclusions"), the command palette uses it
    public void ShowSection(string tag) =>
        SettingsNav.SelectedItem = SettingsNav.Items.OfType<ListViewItem>().FirstOrDefault(i => i.Tag as string == tag);

    // --- Command palette --------------------------------------------------
    //theme and the sections, from any tab once you type (dark, excl...). they live here, the window
    //only lists them and knows how to open this page (open)
    public sealed class PaletteCommands(Action<string> open) : IPaletteSource
    {
        public IEnumerable<PaletteItem> CommandsFor(string text)
        {
            if (text.Length < 2) yield break;

            var mode = ResourceService.Get("LblTheme/Text");
            foreach (var (key, theme) in new[] { ("ThemeLight", "Light"), ("ThemeDark", "Dark"), ("ThemeSystem", "") })
            {
                var label = $"{mode}: {ResourceService.Get(key + "/Content")}";
                if (label.Contains(text, StringComparison.CurrentCultureIgnoreCase))
                    yield return new("", label, "", () => (Application.Current as App)?.SetTheme(theme));
            }

            var settings = ResourceService.Get("AppMenuSettings/Text");
            foreach (var tag in Sections.Keys)
            {
                var label = $"{settings} › {ResourceService.Get($"SettingsNav{tag}/Content")}";
                if (label.Contains(text, StringComparison.CurrentCultureIgnoreCase)) yield return new(Glyphs[tag], label, "", () => open(tag));
            }
        }
    }

    // --- Donation banner --------------------------------------------------

    private void DonationBanner_Dismiss(object sender, RoutedEventArgs e) =>
        DonationBanner.IsOpen = false;

    private async void Link_Donate(object sender, RoutedEventArgs e) => await AppLinks.OpenAsync(AppLinks.Donate);
}
