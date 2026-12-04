using System.Globalization;
using FluentCleaner.Services;
using FluentCleaner.ViewModels;
using FluentCleaner.Views.Settings;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;

namespace FluentCleaner.Views;

// Settings shell: section list left, one page per section right (Views/Settings).
// new section = new page + one line in Sections + one ListViewItem
public sealed partial class SettingsPage : Page
{
    private static readonly Dictionary<string, Type> Sections = new()
    {
        ["General"]    = typeof(GeneralSettingsPage),
        ["Cookies"]    = typeof(CookiesSettingsView),
        ["Exclusions"] = typeof(ExclusionsSettingsPage),
        ["Tasks"]      = typeof(TasksSettingsPage),
        ["History"]    = typeof(HistorySettingsPage),
        ["AI"]         = typeof(AiSettingsPage),
        ["Scheduler"]  = typeof(SchedulerSettingsPage),
        ["About"]      = typeof(AboutSettingsPage),
    };

    private static readonly Dictionary<string, int[]> DonationAmounts = new()
    {
        ["EUR"] = [5, 10, 25, 50, 100, 200, 500, 1000],
        ["USD"] = [5, 10, 25, 50, 100, 200, 500, 1000],
        ["GBP"] = [5, 10, 25, 50, 100, 200, 500, 1000],
        ["CHF"] = [5, 10, 25, 50, 100, 200, 500, 1000],
        ["CAD"] = [10, 20, 50, 100, 200, 400, 750, 1500],
        ["AUD"] = [10, 20, 50, 100, 200, 400, 750, 1500],
        ["JPY"] = [500, 1000, 2500, 5000, 10000, 20000, 50000, 100000, 150000]
    };

    // one ViewModel for all section pages, handed over on navigation
    public SettingsPageViewModel ViewModel { get; } = new();

    public SettingsPage()
    {
        InitializeComponent();
        InitializeDonationOptions();
        SettingsNav.SelectedIndex = 0;   // opens General

        // every time the tab shows: re-read settings.json (a right-click exclusion may have changed it)
        Loaded += (_, _) => ViewModel.Refresh();
    }

    private void SettingsNav_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (SettingsNav.SelectedItem is not ListViewItem { Tag: string tag } || !Sections.TryGetValue(tag, out var page)) return;
        SectionFrame.Navigate(page, ViewModel, new SuppressNavigationTransitionInfo());
    }

    // --- Donation banner --------------------------------------------------

    private void DonationBanner_Dismiss(object sender, RoutedEventArgs e) =>
        DonationBanner.IsOpen = false;

    private void InitializeDonationOptions()
    {
        DonationCurrencyBox.ItemsSource = DonationAmounts.Keys;

        var localCurrency = RegionInfo.CurrentRegion.ISOCurrencySymbol;
        DonationCurrencyBox.SelectedItem = DonationAmounts.ContainsKey(localCurrency)
            ? localCurrency
            : "EUR";
    }

    private void DonationCurrencyBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DonationCurrencyBox.SelectedItem is not string currency) return;

        DonationAmountBox.ItemsSource = DonationAmounts[currency]
            .Cast<object>()
            .Append(ResourceService.Get("Donation_OtherAmount"))
            .ToArray();
        DonationAmountBox.SelectedIndex = 1; // sensible second tier for every currency
    }

    private void DonationAmountBox_SelectionChanged(object sender, SelectionChangedEventArgs e) =>
        DonationCurrencyBox.IsEnabled = DonationAmountBox.SelectedItem is int;

    private async void Link_Donate(object sender, RoutedEventArgs e)
    {
        try
        {
            if (DonationAmountBox.SelectedItem is string)
            {
                await AppLinks.OpenAsync(AppLinks.Donate);
                return;
            }

            if (DonationAmountBox.SelectedItem is not int amount ||
                DonationCurrencyBox.SelectedItem is not string currency)
                return;

            await AppLinks.OpenAsync(AppLinks.CreatePayPalDonationUrl(amount, currency));
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
    }

    private async void Link_KoFi(object sender, RoutedEventArgs e)
    {
        try { await AppLinks.OpenAsync(AppLinks.KoFi); }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
    }
}
