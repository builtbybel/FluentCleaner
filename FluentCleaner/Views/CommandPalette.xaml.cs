using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;

namespace FluentCleaner.Views;

// one line in the command palette: icon, text, shortcut hint, what it does
public sealed record PaletteItem(string Glyph, string Text, string Shortcut, Action Run);

// the command palette, all of it. the window hands in its commands, the page in front and settings add their own (IPaletteSource)
public sealed partial class CommandPalette : UserControl
{
    private List<PaletteItem> _commands = [];
    private IPaletteSource[] _sources = [];

    public CommandPalette() => InitializeComponent();

    // commands: always there. sources: get the typed text and add what fits (the page in front, settings...)
    public void Show(FrameworkElement anchor, IEnumerable<PaletteItem> commands, params IPaletteSource?[] sources)
    {
        _commands = [.. commands];
        _sources = [.. sources.OfType<IPaletteSource>()];
        Box.Text = "";
        Fill("");
        Bar.ShowAt(anchor);
    }

    private void Bar_Opened(object sender, object e) => Box.Focus(FocusState.Programmatic);

    private void Box_TextChanged(object sender, TextChangedEventArgs e) => Fill(Box.Text.Trim());

    // the window's commands that match first, then each source's. they get the text and look up their own stuff
    private void Fill(string text)
    {
        var items = _commands.Where(c => c.Text.Contains(text, StringComparison.CurrentCultureIgnoreCase)).ToList();
        foreach (var source in _sources) items.AddRange(source.CommandsFor(text));
        Results.ItemsSource = items;
        Results.SelectedIndex = items.Count > 0 ? 0 : -1;
    }

    // arrows pick, Enter runs. Esc closes on its own, it's a flyout
    private void Box_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        var last = Results.Items.Count - 1;
        if (e.Key == VirtualKey.Down) Results.SelectedIndex = Math.Min(Results.SelectedIndex + 1, last);
        else if (e.Key == VirtualKey.Up) Results.SelectedIndex = Math.Max(Results.SelectedIndex - 1, 0);
        else if (e.Key == VirtualKey.Enter) Run(Results.SelectedItem as PaletteItem);
        else return;
        if (Results.SelectedItem is { } selected) Results.ScrollIntoView(selected);
        e.Handled = true;
    }

    private void Results_ItemClick(object sender, ItemClickEventArgs e) => Run(e.ClickedItem as PaletteItem);

    // bar first, then the action. a flyout the action opens would fight the closing bar
    private void Run(PaletteItem? item)
    {
        if (item is null) return;
        Bar.Hide();
        DispatcherQueue.TryEnqueue(() => item.Run());
    }
}
