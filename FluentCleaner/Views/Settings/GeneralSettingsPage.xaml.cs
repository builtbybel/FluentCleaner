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
    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        ViewModel = (SettingsPageViewModel)e.Parameter;
        ViewModel.PropertyChanged -= ViewModel_PropertyChanged;   // cached page, this runs on every visit
        ViewModel.PropertyChanged += ViewModel_PropertyChanged;
    }

    // a downloaded database only counts after a restart, the cleaner read the old one at start
    private async void ViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(ViewModel.RestartRequired) || !ViewModel.RestartRequired) return;
        ViewModel.RestartRequired = false;   // so the next download asks again
        await AskRestartAsync();
    }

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

    private async void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FileOpenPicker(App.MainWindowId) { SuggestedStartLocation = PickerLocationId.Downloads };
        picker.FileTypeFilter.Add(".ini");

        var file = await picker.PickSingleFileAsync();
        if (file is not null)
            ViewModel.CustomPath = file.Path;
    }
}
