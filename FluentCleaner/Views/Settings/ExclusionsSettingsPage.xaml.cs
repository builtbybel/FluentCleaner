using FluentCleaner.Services;
using FluentCleaner.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace FluentCleaner.Views.Settings;

// Settings > Exclusions
public sealed partial class ExclusionsSettingsPage : Page
{
    public SettingsPageViewModel ViewModel { get; private set; } = null!;

    public ExclusionsSettingsPage() => InitializeComponent();

    protected override void OnNavigatedTo(NavigationEventArgs e) => ViewModel = (SettingsPageViewModel)e.Parameter;

    // Built-in protected paths, always skipped whatever the database says.
    private async void ProtectedPaths_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var list = new TextBox
            {
                Text            = string.Join("\n", CleaningService.ProtectedPaths),
                IsReadOnly      = true,
                FontFamily      = new Microsoft.UI.Xaml.Media.FontFamily("Consolas"),
                FontSize        = 12,
                TextWrapping    = TextWrapping.NoWrap,
                AcceptsReturn   = true,
                BorderThickness = new Thickness(0)
            };

            await new ContentDialog
            {
                XamlRoot        = XamlRoot,
                RequestedTheme  = ActualTheme,
                Title           = ResourceService.Get("DlgProtectedTitle"),
                Content         = new StackPanel
                {
                    Spacing  = 10,
                    Children =
                    {
                        new TextBlock { Text = ResourceService.Get("DlgProtectedDesc"), TextWrapping = TextWrapping.Wrap },
                        list
                    }
                },
                CloseButtonText = ResourceService.Get("DlgExplainClose")
            }.ShowAsync();
        }
        catch { }
    }
}
