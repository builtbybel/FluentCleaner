using FluentCleaner.Services;
using FluentCleaner.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.Storage.Pickers;

namespace FluentCleaner.Views;

//databases and rule packs, one window. "Database" down in the cleaner opens it, the palette too
public sealed partial class DatabasesDialog : ContentDialog
{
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
        Opened += (_, _) => { Fit(XamlRoot, null); XamlRoot.Changed += Fit; };
        Closed += (_, _) => XamlRoot.Changed -= Fit;
    }

    // small window: the dialog shrinks with it instead of getting cut off, the page inside scrolls then
    private void Fit(XamlRoot root, XamlRootChangedEventArgs? _)
    {
        Root.Width  = Math.Clamp(root.Size.Width - 48, 320, 880);
        Root.Height = Math.Clamp(root.Size.Height - 48, 240, 560);
    }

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

    private void Close_Click(object sender, RoutedEventArgs e) => Hide();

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
