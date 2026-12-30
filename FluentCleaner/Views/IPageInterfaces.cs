using Microsoft.UI.Xaml.Controls;

namespace FluentCleaner.Views;

/// <summary>Pages that support the global TitleBar search box implement this.</summary>
public interface ISearchablePage
{
    void OnSearch(string text);
}

/// <summary>
/// Pages with their own actions implement this; they appear at the top of the app menu
/// (the ∨ beside the plus) whenever the page is the one in front.
/// </summary>
public interface IPageActions
{
    void BuildActions(MenuFlyout flyout);
}

/// <summary>
/// Pages that can reload their content. Refresh in the app menu and F5 call this.
/// </summary>
public interface IRefreshablePage
{
    void Refresh();
}

/// <summary>
/// Anything that adds its own lines (the page in front, settings) to the command palette (Ctrl+K): they get what's typed, hand back what fits.
/// </summary>
public interface IPaletteSource
{
    IEnumerable<PaletteItem> CommandsFor(string text);
}

// flyout.AddItem("Text", () => ...): a menu entry in one line instead of three. pages build their app menu items with it
public static class MenuFlyoutExtensions
{
    public static void AddItem(this MenuFlyout flyout, string label, Action action)
    {
        var item = new MenuFlyoutItem { Text = label };
        item.Click += (_, _) => action();
        flyout.Items.Add(item);
    }
}