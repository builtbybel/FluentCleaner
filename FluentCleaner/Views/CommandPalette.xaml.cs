using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;

namespace FluentCleaner.Views;

// one line in the command bar: icon, text, shortcut hint, what it does
public sealed record PaletteItem(string Glyph, string Text, string Shortcut, Action Run);

// the command bar, all of it. the window hands in its commands, the page in front adds its own (IPaletteSource)
public sealed partial class CommandPalette : UserControl
{
    private List<PaletteItem> _commands = [];
    private IPaletteSource? _page;

    public CommandPalette() => InitializeComponent();

    public void Show(FrameworkElement anchor, IEnumerable<PaletteItem> commands, IPaletteSource? page)
    {
        _commands = [.. commands];
        _page = page;
        Box.Text = "";
        Fill("");
        Bar.ShowAt(anchor);
    }

    private void Bar_Opened(object sender, object e) => Box.Focus(FocusState.Programmatic);

    private void Box_TextChanged(object sender, TextChangedEventArgs e) => Fill(Box.Text.Trim());

    // the window's commands that match first, then the page's. it gets the text and looks up its own stuff
    private void Fill(string text)
    {
        var items = _commands.Where(c => c.Text.Contains(text, StringComparison.CurrentCultureIgnoreCase)).ToList();
        if (_page is not null) items.AddRange(_page.CommandsFor(text));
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
