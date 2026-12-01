using System.Diagnostics;
using FluentCleaner.Services;
using FluentCleaner.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.Windows.Storage.Pickers;

namespace FluentCleaner.Views.Settings;

// Settings > General: appearance and the databases
public sealed partial class GeneralSettingsPage : Page
{
    private bool _pageReady;   // the language box fires once while loading, that's no reason to ask for a restart

    public SettingsPageViewModel ViewModel { get; private set; } = null!;

    public GeneralSettingsPage()
    {
        InitializeComponent();

        // x:Uid doesn't reach a Run.
        RunWinapp3Desc.Text = ResourceService.Get("LblWinapp3Desc/Text");
        Loaded += (_, _) => _pageReady = true;
    }

    // the shell hands its one ViewModel to every section page
    protected override void OnNavigatedTo(NavigationEventArgs e) => ViewModel = (SettingsPageViewModel)e.Parameter;

    private async void LangCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_pageReady || ViewModel.IsRefreshing) return;

        try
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
        catch { }
    }

    private async void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var picker = new FileOpenPicker(App.MainWindowId) { SuggestedStartLocation = PickerLocationId.Downloads };
            picker.FileTypeFilter.Add(".ini");

            var file = await picker.PickSingleFileAsync();
            if (file is not null)
                ViewModel.CustomPath = file.Path;
        }
        catch { }
    }

    private void OpenSettingsFolder_Click(object sender, RoutedEventArgs e)
    {
        var dir = Path.GetDirectoryName(AppSettings.ActiveSettingsPath);
        if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
        using var _ = Process.Start(new ProcessStartInfo("explorer.exe", $"\"{dir}\"") { UseShellExecute = true });
    }
}
