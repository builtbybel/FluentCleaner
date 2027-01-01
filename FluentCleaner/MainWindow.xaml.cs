using FluentCleaner.Services;
using FluentCleaner.Views;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using PageKind = FluentCleaner.Services.PluginCatalog.PageKind;

namespace FluentCleaner;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ExtendsContentIntoTitleBar = true;                                        //tabs sit in the title bar
        SetTitleBar(TitleDragRegion);                                             //the empty strip drags the window

        InsiderLabel.Text = AppInfo.InsiderSubtitle;                              //"Insider" next to the caption buttons
        AppMenuSearch.Text = ResourceService.Get("SearchBox/PlaceholderText");    //search entry in the app menu
        AppMenuVersion.Text = $"FluentCleaner {AppInfo.VersionString} · {(AppInfo.IsInsider ? "Insider" : "Stable")}";   //bottom of the app menu

        DispatcherQueue.TryEnqueue(() =>                                          //queued: window shows ~50 ms sooner
        {
            var kinds = TabSession.ToRestore();                                   //last time's tabs, in their order
            var cleaner = kinds.IndexOf(PluginCatalog.Cleaner);
            for (int i = 0; i < kinds.Count; i++) AddTab(kinds[i], lazy: i != cleaner);   //cleaner now, the rest on first click
        });
        Closed += (_, _) => TabSession.Save(Tabs.TabItems.OfType<TabViewItem>()  //remember open tabs for next start
                                .Select(t => PageTypeOf(t.Tag as Frame)).OfType<Type>());

        SizeChanged += (_, _) => UpdateCaptionInset();                            //keep room for min/max/close
        UpdateCaptionInset();
    }

    // --- Tabs -----------------------------------------------------------------

    private Frame? ActiveFrame => (Tabs.SelectedItem as TabViewItem)?.Tag as Frame;

    private object? ActivePage => ActiveFrame?.Content;

    //opens a page as new tab and returns it (Rule Lab uses it)
    public T OpenTab<T>(string header) where T : Page =>
        (T)AddTab(new PageKind(typeof(T), "", "", header)).Content;   //beaker icon, the header is the rule name

    // lazy: only name and icon now, the page itself gets built the first time the tab shows (ShowPage)
    private Frame AddTab(PageKind kind, bool lazy = false)
    {
        var frame = new Frame { Tag = kind };
        if (!lazy) ShowPage(frame);

        //MinWidth = Explorer tab width, MaxWidth+ trimming for long Rule Lab names
        var label = PluginCatalog.Label(kind);
        var tab = new TabViewItem
        {
            Header = new TextBlock { Text = label, FontSize = 14, TextTrimming = TextTrimming.CharacterEllipsis },
            IconSource = Icon(kind),
            Tag = frame,
            // the first cleaner stays wherever it sits, its X was just noise. a second one from "+" can go again
            IsClosable = kind.PageType != typeof(CleanerPage) || Tabs.TabItems.OfType<TabViewItem>().Any(t => !t.IsClosable),
            MinWidth = 180,
            MaxWidth = 240
        };
        ToolTipService.SetToolTip(tab, label);
        Tabs.TabItems.Add(tab);

        if (!lazy) Tabs.SelectedIndex = Tabs.TabItems.Count - 1;   // selecting would build the page right away
        return frame;
    }

    // builds the page if the tab hasn't been shown yet. no page transition: it read as lag
    private static void ShowPage(Frame? frame)
    {
        if (frame is { Content: null, Tag: PageKind kind })
            frame.Navigate(kind.PageType, null, new SuppressNavigationTransitionInfo());
    }

    // also knows tabs whose page isn't built yet
    private static Type? PageTypeOf(Frame? frame) => frame?.SourcePageType ?? (frame?.Tag as PageKind)?.PageType;

    // every tab its glyph. the app icon sits on the menu button, once is enough
    private static IconSource Icon(PageKind kind) => new FontIconSource { Glyph = kind.Glyph };

    private void Tabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        SearchBox.Text = "";
        UpdateSearchIndicator();
        if (e.RemovedItems.FirstOrDefault() is TabViewItem { Tag: Frame old }
            && old.Content is ISearchablePage searchable)
            searchable.OnSearch("");

        ShowPage(ActiveFrame);   //a restored tab builds its page now
        PageHost.Child = ActiveFrame;

        SyncSearchState();
    }

    //The last tab can't be closed
    private void Tabs_TabCloseRequested(TabView sender, TabViewTabCloseRequestedEventArgs args)
    {
        if (Tabs.TabItems.Count > 1)
            Tabs.TabItems.Remove(args.Tab);
    }

    private void NewTabFlyout_Opening(object sender, object e)
    {
        NewTabFlyout.Items.Clear();

        foreach (var kind in PluginCatalog.Visible)   //switched-off tools stay out (Settings > Tools)
        {
            var item = new MenuFlyoutItem
            {
                Text = PluginCatalog.Label(kind),
                Icon = Icon(kind).CreateIconElement()
            };
            item.Click += (_, _) => AddTab(kind);
            NewTabFlyout.Items.Add(item);
        }
    }

    // Settings opens only once;a second click selects the open tab
    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var open = Tabs.TabItems.OfType<TabViewItem>().FirstOrDefault(
            t => PageTypeOf(t.Tag as Frame) == typeof(SettingsPage));

        if (open is not null) Tabs.SelectedItem = open;
        else AddTab(PluginCatalog.Settings);
    }

    // --- Command palette (Ctrl+K) ----------------------------------------------

    // only the window's own commands live here. the palette is Views/CommandPalette, the page in front and settings add their own lines
    // the plugins window lives on the cleaner, and the first cleaner is always there. opens on the rule packs
    private void Plugins_Click(object sender, RoutedEventArgs e) => Tabs.TabItems.OfType<TabViewItem>().Select(t => (t.Tag as Frame)?.Content).OfType<CleanerPage>().FirstOrDefault()?.OpenDatabases(Tabs, 1);

    private void Palette_Click(object sender, RoutedEventArgs e)
    {
        var commands = PluginCatalog.Visible.Select(k => new PaletteItem(k.Glyph, PluginCatalog.Label(k), "", () => AddTab(k))).ToList();
        if (ActivePage is IRefreshablePage page) commands.Add(new("", ResourceService.Get("St_MenuRefresh"), "F5", page.Refresh));
        if (ActivePage is ISearchablePage) commands.Add(new("", AppMenuSearch.Text, "Ctrl+F", () => Search_Click(this, new())));
        commands.Add(new("", ResourceService.Get("AppMenuSettings/Text"), "", () => Settings_Click(this, new())));
        commands.Add(new("", ResourceService.Get("AppMenuUpdates/Text"), "", () => CheckUpdates_Click(this, new())));
        Palette.Show(Tabs, commands, ActivePage as IPaletteSource, new SettingsPage.PaletteCommands(OpenSettingsAt));
    }

    // settings tab up front (opened or picked), then the section
    private void OpenSettingsAt(string section)
    {
        Settings_Click(this, new());
        (ActivePage as SettingsPage)?.ShowSection(section);
    }

    // --- App menu (∨) -----------------------------------------------------------

    private async void Website_Click(object sender, RoutedEventArgs e) =>
        await AppLinks.OpenAsync(AppLinks.Site);

    private async void CheckUpdates_Click(object sender, RoutedEventArgs e) =>
        await AppLinks.OpenAsync(AppLinks.CreateUpdateUrl("modern", AppInfo.VersionString));

    private int _pageActionCount;   //items currently inserted above the separator

    // The active page's actions on top, rebuilt on every open.
    private void AppMenu_Opening(object sender, object e)
    {
        for (int i = 0; i < _pageActionCount; i++)
            AppMenu.Items.RemoveAt(0);
        _pageActionCount = 0;

        // every page that can reload gets Refresh, no page has to add it itself
        if (ActivePage is IRefreshablePage refreshable)
        {
            var refresh = new MenuFlyoutItem { Text = ResourceService.Get("St_MenuRefresh") };
            refresh.Click += (_, _) => refreshable.Refresh();
            AppMenu.Items.Insert(_pageActionCount++, refresh);
        }

        if (ActivePage is IPageActions provider)
        {
            // Built in a spare flyout and moved over: an item can have only one parent
            var scratch = new MenuFlyout();
            provider.BuildActions(scratch);
            var items = scratch.Items.ToList();
            scratch.Items.Clear();
            foreach (var item in items)
                AppMenu.Items.Insert(_pageActionCount++, item);
        }

        AppMenuSeparator.Visibility = _pageActionCount > 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void Refresh_Invoked(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        if (ActivePage is not IRefreshablePage page) return;
        page.Refresh();
        args.Handled = true;
    }

    // --- Search ---------------------------------------------------------------

    // Disabled on pages without search, which also turns off Ctrl+F.
    private void SyncSearchState() => AppMenuSearch.IsEnabled = ActivePage is ISearchablePage;

    // Queued so the menu has closed before the search box opens.
    // top right, Edge does it there too. under the menu button it covered the first rows
    private void Search_Click(object sender, RoutedEventArgs e) =>
        DispatcherQueue.TryEnqueue(() => SearchFlyout.ShowAt(Tabs));

    private void SearchFlyout_Opened(object sender, object e) =>
        SearchBox.Focus(FocusState.Programmatic);

    private void SearchBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs e)
    {
        if (e.Reason == AutoSuggestionBoxTextChangeReason.UserInput
            && ActivePage is ISearchablePage page)
            page.OnSearch(sender.Text);

        UpdateSearchIndicator();
    }

    public void ClearSearch()
    {
        SearchBox.Text = "";
        UpdateSearchIndicator();
        if (ActivePage is ISearchablePage page) page.OnSearch("");
    }

    // Two glyphs instead of recolouring one, so both follow a theme switch.
    private void UpdateSearchIndicator()
    {
        bool active = !string.IsNullOrEmpty(SearchBox.Text);
        MenuGlyphActive.Visibility = active ? Visibility.Visible : Visibility.Collapsed;
    }

    // Width of the caption buttons. RightInset is in physical pixels, hence the scale
    private void UpdateCaptionInset()
    {
        double scale = Content?.XamlRoot?.RasterizationScale ?? 1.0;
        if (scale <= 0) scale = 1.0;

        CaptionSpacer.Width = AppWindow.TitleBar.RightInset / scale;
    }
}