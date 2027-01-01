using FluentCleaner.Services;
using FluentCleaner.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.Windows.Storage.Pickers;

namespace FluentCleaner.Views;

//databases and rule packs, one page over the whole window. "Database" down in the cleaner opens it, the palette and the app menu too
public sealed partial class DatabasesDialog : UserControl
{
    private readonly Popup _popup = new();
    private readonly TaskCompletionSource _closed = new();

    public DatabasesViewModel ViewModel { get; }

    public DatabasesDialog(DatabasesViewModel viewModel, int page = 0)   // 0 databases, 1 rule packs
    {
        ViewModel = viewModel;
        InitializeComponent();
        RunWinapp3Desc.Text = ResourceService.Get("LblWinapp3Desc/Text");   //x:Uid doesn't reach a Run
        RunWinsys2Desc.Text = ResourceService.Get("LblWinsys2Desc/Text");
        CustomLabel.Text    = ResourceService.Get("NavCustom/Content");     //"Custom", already in every language
        OpenFolderText.Text = ResourceService.Get("St_CustomMenuOpenFolder"); //same as the Custom tab's menu
        ToolTipService.SetToolTip(CloseButton, ResourceService.Get("DlgExplainClose"));
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(CloseButton, ResourceService.Get("DlgExplainClose"));   // screen readers get the word too
        Nav.SelectedIndex = page;
    }

    // a popup the size of the window, so nothing in MainWindow has to know. done when it closes
    public Task ShowAsync(FrameworkElement host)
    {
        RequestedTheme = host.ActualTheme;
        (_popup.XamlRoot, _popup.Child) = (host.XamlRoot, this);
        Fit(host.XamlRoot, null);
        host.XamlRoot.Changed += Fit;
        _popup.Closed += (_, _) => { host.XamlRoot.Changed -= Fit; _closed.TrySetResult(); };
        // focus moves in once it's drawn, else it stays on whatever opened it and Esc goes there
        Loaded += (_, _) => DispatcherQueue.TryEnqueue(() => Search.Focus(FocusState.Programmatic));
        // Esc closes. an accelerator doesn't reach into a popup, and the search box would eat the key anyway
        AddHandler(KeyDownEvent, new KeyEventHandler((_, e) => { if (e.Key == Windows.System.VirtualKey.Escape) _popup.IsOpen = false; }), true);
        _popup.IsOpen = true;
        return _closed.Task;
    }

    // follows the window when it gets resized
    private void Fit(XamlRoot root, XamlRootChangedEventArgs? _) => (Width, Height) = (root.Size.Width, root.Size.Height);

    // two pages, so just two panels. every nav entry but the first is the packs page with another filter (its Tag).
    // the packs load the first time you look at them
    private async void Nav_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Nav.SelectedItem is not ListViewItem { Tag: string view } item) return;
        bool packs = view != "db";
        DatabasesPage.Visibility = packs ? Visibility.Collapsed : Visibility.Visible;
        PacksPage.Visibility     = packs ? Visibility.Visible : Visibility.Collapsed;
        PacksCount.Visibility    = PacksPage.Visibility;
        PageTitle.Text    = (item.Content as Panel)?.Children.OfType<TextBlock>().FirstOrDefault()?.Text ?? "";
        PageSubtitle.Text = ResourceService.Get(packs ? "LblRulePacksDesc" : "LblDatabaseDesc/Text");
        if (!packs) return;
        ViewModel.ShowPacks(view);
        await ViewModel.LoadPacksAsync();
    }

    private void Search_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs e)
    {
        ViewModel.ShowPacks(search: sender.Text);
        if (Nav.SelectedIndex == 0 && sender.Text.Length > 0) Nav.SelectedIndex = 1;   // typed on the database page, off to the packs
    }

    private void Close_Click(object sender, RoutedEventArgs e) => _popup.IsOpen = false;

    private async void Browse_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FileOpenPicker(App.MainWindowId) { SuggestedStartLocation = PickerLocationId.Downloads };
        picker.FileTypeFilter.Add(".ini");
        if (await picker.PickSingleFileAsync() is not { } file) return;
        ViewModel.UseCustomFile(file.Path);
    }

    // install and remove are the pack's own commands, a click on the row shows what it cleans
    private async void Packs_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is RulePack pack) await pack.ToggleTargetsAsync();
    }

    // the packs are just files in there, same folder the Custom tab shows
    private void OpenFolder_Click(object sender, RoutedEventArgs e)
    {
        Directory.CreateDirectory(CustomEntryService.CustomDir);
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = CustomEntryService.CustomDir, UseShellExecute = true });
    }
}
