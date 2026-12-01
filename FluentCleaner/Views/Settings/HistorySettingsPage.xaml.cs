using FluentCleaner.ViewModels;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace FluentCleaner.Views.Settings;

// Settings > History
public sealed partial class HistorySettingsPage : Page
{
    public SettingsPageViewModel ViewModel { get; private set; } = null!;

    public HistorySettingsPage() => InitializeComponent();

    protected override void OnNavigatedTo(NavigationEventArgs e) => ViewModel = (SettingsPageViewModel)e.Parameter;
}
