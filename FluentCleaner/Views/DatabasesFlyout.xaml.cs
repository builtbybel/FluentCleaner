using FluentCleaner.Services;
using FluentCleaner.ViewModels;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.Storage.Pickers;

namespace FluentCleaner.Views;

// "Database" down in the cleaner's footer. everything lives in here,
// the page just hears Changed and reloads
public sealed partial class DatabasesFlyout : UserControl
{
    public DatabasesViewModel ViewModel { get; } = new();

    // straight from the ViewModel
    public event Action? Changed
    {
        add    => ViewModel.Changed += value;
        remove => ViewModel.Changed -= value;
    }

    public DatabasesFlyout()
    {
        InitializeComponent();
        RunWinapp3Desc.Text = ResourceService.Get("LblWinapp3Desc/Text");   // x:Uid doesn't reach a Run
        RunWinsys2Desc.Text = ResourceService.Get("LblWinsys2Desc/Text");
        CustomLabel.Text    = ResourceService.Get("NavCustom/Content");     // "Custom", already in every language

        // low priority, nobody hovers that fast. cleaner first
        Loaded += (_, _) => DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, ViewModel.Refresh);
    }

    private void Flyout_Opening(object sender, object e) => ViewModel.Refresh();

    // the picker kills the flyout, so a picked file gets applied right away. no second click
    private async void Browse_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FileOpenPicker(App.MainWindowId) { SuggestedStartLocation = PickerLocationId.Downloads };
        picker.FileTypeFilter.Add(".ini");
        if (await picker.PickSingleFileAsync() is not { } file) return;
        ViewModel.UseCustomFile(file.Path);
    }
}
