using FluentCleaner.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace FluentCleaner.Views;

public sealed partial class TerminalPage : Page
{
    public CliViewModel ViewModel { get; } = new();

    private bool _initialized;

    public TerminalPage()
    {
        InitializeComponent();
        ViewModel.Output.CollectionChanged += (_, _) =>
            OutputScroller.ChangeView(null, double.MaxValue, null);

        Loaded += async (_, _) =>
        {
            try
            {
                if (_initialized) return;
                _initialized = true;
                await ViewModel.InitAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"TerminalPage.Loaded failed: {ex.Message}");
            }
        };
    }

    private void Input_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs e)
    {
        if (e.Reason == AutoSuggestionBoxTextChangeReason.UserInput)
            sender.ItemsSource = ViewModel.GetSuggestions(sender.Text);
    }

    private async void Input_QuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs e)
    {
        try
        {
            var text = e.ChosenSuggestion as string ?? e.QueryText;
            if (string.IsNullOrWhiteSpace(text)) return;
            sender.Text = "";
            sender.ItemsSource = null;  // force suggestion popup closed
            await ViewModel.ExecuteAsync(text);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"TerminalPage.Input_QuerySubmitted failed: {ex.Message}");
        }
    }
}
