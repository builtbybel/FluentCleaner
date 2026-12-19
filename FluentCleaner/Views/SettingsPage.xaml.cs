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

    // one ViewModel for all section pages, handed over on navigation
    public SettingsPageViewModel ViewModel { get; } = new();

    public SettingsPage()
    {
        InitializeComponent();
        SupportButton.Content = ResourceService.Get("AppMenuDonate/Text");   // "Support the project", already translated
        SettingsNav.SelectedIndex = 0;   // opens General

        // every time the tab shows: re-read settings.json (a right-click exclusion may have changed it)
        Loaded += (_, _) => ViewModel.Refresh();
    }

    private void SettingsNav_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (SettingsNav.SelectedItem is not ListViewItem { Tag: string tag } || !Sections.TryGetValue(tag, out var page)) return;
        SectionFrame.Navigate(page, ViewModel, new SuppressNavigationTransitionInfo());
    }

    // --- Donation banner --------------------------------------------------

    private void DonationBanner_Dismiss(object sender, RoutedEventArgs e) =>
        DonationBanner.IsOpen = false;

    private async void Link_Donate(object sender, RoutedEventArgs e) => await AppLinks.OpenAsync(AppLinks.Donate);
}
