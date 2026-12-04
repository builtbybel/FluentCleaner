using System.Diagnostics;
using FluentCleaner.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FluentCleaner.Views.Settings;

// Settings > Scheduler;reads the task from Windows every time the page shows
public sealed partial class SchedulerSettingsPage : Page
{
    private bool _pageReady;   // filling the controls fires their events, ignore those

    public SchedulerSettingsPage()
    {
        InitializeComponent();
        SchedulerFrequencyBox.ItemsSource = new[]
        {
            ResourceService.Get("Scheduler_FreqDaily"),
            ResourceService.Get("Scheduler_FreqWeekly"),
            ResourceService.Get("Scheduler_FreqLogon"),
        };
        Loaded += async (_, _) =>
        {
            _pageReady = false;
            await LoadSchedulerSettingsAsync();
            _pageReady = true;
        };
    }

    private async Task LoadSchedulerSettingsAsync()
    {
        var settings = AppSettings.Instance;
        SchedulerFrequencyBox.SelectedIndex = settings.ModernSchedulerFrequency switch
        {
            "Weekly" => 1,
            "Logon"  => 2,
            _        => 0,
        };

        SchedulerTimePicker.Time = TimeSpan.TryParse(settings.ModernSchedulerTime, out var time)
            ? time
            : new TimeSpan(3, 0, 0);
        SchedulerShutdownCheck.IsChecked = settings.ModernSchedulerShutdownAfter;

        var exists = await Task.Run(TaskSchedulerService.Exists);
        SchedulerEnabledToggle.IsOn = exists;
        SetSchedulerStatus(exists);
        SchedulerResultText.Text = "";
        UpdateSchedulerControls();
    }

    private void SchedulerEnabled_Toggled(object sender, RoutedEventArgs e)
    {
        if (_pageReady)
            UpdateSchedulerControls();
    }

    private void SchedulerFrequency_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_pageReady)
            UpdateSchedulerControls();
    }

    private void UpdateSchedulerControls()
    {
        var enabled = SchedulerEnabledToggle.IsOn;
        SchedulerFrequencyBox.IsEnabled = enabled;
        SchedulerTimePicker.IsEnabled = enabled && SchedulerFrequencyBox.SelectedIndex != 2;
        SchedulerShutdownCheck.IsEnabled = enabled;
    }

    private void SaveSchedulerSettings()
    {
        var settings = AppSettings.Instance;
        settings.ModernSchedulerFrequency = SchedulerFrequencyBox.SelectedIndex switch
        {
            1 => "Weekly",
            2 => "Logon",
            _ => "Daily",
        };
        settings.ModernSchedulerTime = SchedulerTimePicker.Time.ToString(@"hh\:mm");
        settings.ModernSchedulerShutdownAfter = SchedulerShutdownCheck.IsChecked == true;
        settings.Save();
    }

    private void SetSchedulerStatus(bool active) =>
        SchedulerStatusText.Text = ResourceService.Get(
            active ? "Scheduler_StatusActive" : "Scheduler_StatusInactive");

    private async void SchedulerApply_Click(object sender, RoutedEventArgs e)
    {
        SaveSchedulerSettings();
        SchedulerApplyButton.IsEnabled = false;
        SchedulerResultText.Text = ResourceService.Get("Scheduler_Applying");

        try
        {
            (bool Ok, string Message) result;
            if (!SchedulerEnabledToggle.IsOn)
            {
                result = await Task.Run(TaskSchedulerService.Delete);
            }
            else
            {
                var frequency = SchedulerFrequencyBox.SelectedIndex switch
                {
                    1 => SchedulerFrequency.Weekly,
                    2 => SchedulerFrequency.Logon,
                    _ => SchedulerFrequency.Daily,
                };
                var scheduledTime = SchedulerTimePicker.Time;
                var shutdownAfter = SchedulerShutdownCheck.IsChecked == true;
                result = await Task.Run(() => TaskSchedulerService.CreateOrUpdate(
                    frequency,
                    scheduledTime,
                    shutdownAfter));
            }

            SchedulerResultText.Text = $"{(result.Ok ? "✓" : "✗")} {result.Message}";
            SetSchedulerStatus(await Task.Run(TaskSchedulerService.Exists));
        }
        catch (Exception ex) { SchedulerResultText.Text = $"✗ {ex.Message}"; }
        finally { SchedulerApplyButton.IsEnabled = true; }
    }

    private void SchedulerOpen_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo("taskschd.msc") { UseShellExecute = true });
        }
        catch { }
    }
}
