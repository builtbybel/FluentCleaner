using FluentCleaner.ViewModels;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace FluentCleaner.Views.Settings;

// Settings > Post-clean tasks
public sealed partial class TasksSettingsPage : Page
{
    public SettingsPageViewModel ViewModel { get; private set; } = null!;

    public TasksSettingsPage() => InitializeComponent();

    protected override void OnNavigatedTo(NavigationEventArgs e) => ViewModel = (SettingsPageViewModel)e.Parameter;
}
