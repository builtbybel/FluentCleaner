using System.Diagnostics;
using FluentCleaner.Services;
using FluentCleaner.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace FluentCleaner.Views.Settings;

// Settings > General: looks and behavior. the databases moved down to the cleaner's footer
public sealed partial class GeneralSettingsPage : Page
{
    private bool _pageReady;   // the language box fires once while loading, that's no reason to ask for a restart

    public SettingsPageViewModel ViewModel { get; private set; } = null!;

    public GeneralSettingsPage()
    {
        InitializeComponent();
        Loaded += (_, _) => _pageReady = true;
    }

    // the shell hands its one ViewModel to every section page
    protected override void OnNavigatedTo(NavigationEventArgs e) => ViewModel = (SettingsPageViewModel)e.Parameter;

    private async void LangCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_pageReady || ViewModel.IsRefreshing) return;
        await AskRestartAsync();
    }

    private async Task AskRestartAsync()
    {
        // Only one ContentDialog at a time; the choice is saved either way.
        if (Microsoft.UI.Xaml.Media.VisualTreeHelper.GetOpenPopupsForXamlRoot(XamlRoot)
                .Any(p => p.Child is ContentDialog)) return;

        var result = await new ContentDialog
        {
            XamlRoot          = XamlRoot,
            RequestedTheme    = ActualTheme,
            Title             = ResourceService.Get("DlgRestartTitle"),
            Content           = ResourceService.Get("DlgRestartMessage"),
            PrimaryButtonText = ResourceService.Get("DlgRestartNow"),
            CloseButtonText   = ResourceService.Get("DlgRestartLater"),
            DefaultButton     = ContentDialogButton.Primary
        }.ShowAsync();

        if (result == ContentDialogResult.Primary)
        {
            Process.Start(AppPaths.ExePath!);
            Application.Current.Exit();
        }
    }
}
