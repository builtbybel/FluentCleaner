using FluentCleaner.Services;
using FluentCleaner.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.Windows.Storage.Pickers;

namespace FluentCleaner.Views.Settings;

// Settings > About: backup/import, version, links
public sealed partial class AboutSettingsPage : Page
{
    public SettingsPageViewModel ViewModel { get; private set; } = null!;
    public string AppVersion => AppInfo.DisplayVersion;
    public Visibility InsiderBadgeVisibility => AppInfo.IsInsider ? Visibility.Visible : Visibility.Collapsed;

    public AboutSettingsPage()
    {
        InitializeComponent();

        // Translator credit: hidden when the language file leaves it empty.
        var credit = ResourceService.Get("LblTranslatorCredit");
        var hasCredit = !string.IsNullOrWhiteSpace(credit) && credit != "LblTranslatorCredit";
        lblTranslatorCredit.Text       = hasCredit ? credit : "";
        lblTranslatorCredit.Visibility = hasCredit ? Visibility.Visible : Visibility.Collapsed;
    }

    protected override void OnNavigatedTo(NavigationEventArgs e) => ViewModel = (SettingsPageViewModel)e.Parameter;

    private async void Link_GitHub(object sender, RoutedEventArgs e)     { try { await AppLinks.OpenAsync(AppLinks.GitHub); } catch { } }
    private async void Link_Issues(object sender, RoutedEventArgs e)     { try { await AppLinks.OpenAsync(AppLinks.Issues); } catch { } }
    private async void Link_Faq(object sender, RoutedEventArgs e)        { try { await AppLinks.OpenAsync(AppLinks.Faq); } catch { } }
    private async void Link_IconCredit(object sender, RoutedEventArgs e) { try { await AppLinks.OpenAsync(AppLinks.IconCredit); } catch { } }

    // --- Export / Import settings -----------------------------------------

    private async void ExportSettings_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var picker = new FileSavePicker(App.MainWindowId) { SuggestedStartLocation = PickerLocationId.Desktop, SuggestedFileName = "settings" };
            picker.FileTypeChoices.Add("JSON", [".json"]);

            var file = await picker.PickSaveFileAsync();
            if (file is null) return;

            AppSettings.ExportTo(file.Path);
            ViewModel.StatusText = ResourceService.Fmt("St_ExportSuccess", Path.GetFileName(file.Path));
        }
        catch (Exception ex) { ViewModel.StatusText = ResourceService.Fmt("St_ExportFailed", ex.Message); }
    }

    // the cookie page picks up the imported keep list itself when it shows next
    private async void ImportSettings_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var picker = new FileOpenPicker(App.MainWindowId) { SuggestedStartLocation = PickerLocationId.Desktop };
            picker.FileTypeFilter.Add(".json");

            var file = await picker.PickSingleFileAsync();
            if (file is null) return;

            AppSettings.ImportFrom(file.Path);
            ViewModel.Refresh();
            ViewModel.StatusText = ResourceService.Fmt("St_ImportSuccess", Path.GetFileName(file.Path));
        }
        catch (Exception ex) { ViewModel.StatusText = ResourceService.Fmt("St_ImportFailed", ex.Message); }
    }
}
