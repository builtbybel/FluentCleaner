using FluentCleaner.Models;
using System.Text;

namespace FluentCleaner.Services;

//Handles /AUTO and /AUTO /SHUTDOWN command-line flags for silent cleaning without UI interaction.
// Called from App.OnLaunched when the flag is detected; writes a detailed log and exits
public static class SilentRunner
{
    private static readonly string LogFile = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "FluentCleaner", "auto.log");

    public static async Task RunAsync(bool shutdown)
    {
        var paths = AppSettings.Instance.ResolveDatabasePaths().ToList();
        if (paths.Count == 0)
            paths.Add(Path.Combine(AppContext.BaseDirectory, "Winapp2.ini"));

        var parser    = new Winapp2Parser();
        var detection = new DetectionService();
        var cleaner   = new CleaningService();

        var allEntries = new List<CleanerEntry>();
        var parsedDbs = await Task.WhenAll(paths.Select(p => parser.ParseFileAsync(p)));
        foreach (var db in parsedDbs)
            allEntries.AddRange(db);

        // Custom/ folder entries;same as the GUI does via CustomEntryService
        allEntries.AddRange(await new CustomEntryService().LoadEnabledEntriesAsync());

        allEntries = allEntries
            .DistinctBy(e => e.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var settings = AppSettings.Instance;
        var saved    = settings.SelectedEntries;
        var selected = allEntries
            .AsParallel()
            .AsOrdered()
            .Where(detection.IsInstalled)
            .Where(e => settings.HasSavedCleanerSelection
                ? saved.Contains(e.Name)
                : (e.Default && !CategoryResolver.TryMapLangSecRef(e).Name.StartsWith("Dangerous ", StringComparison.OrdinalIgnoreCase)))
            .ToList();

        var log          = new StringBuilder();
        int  totalItems  = 0;
        long totalBytes  = 0;

        log.AppendLine($"[{DateTime.Now:yyyy-MM-dd HH:mm}]  FluentCleaner /AUTO{(shutdown ? " /SHUTDOWN" : "")}");
        log.AppendLine(new string('─', 60));

        var entryLogs = new string?[selected.Count];
        int maxConcurrency = Math.Clamp(Environment.ProcessorCount, 4, 16);
        using var throttle = new SemaphoreSlim(maxConcurrency);

        await Task.WhenAll(selected.Select(async (entry, idx) =>
        {
            await throttle.WaitAsync().ConfigureAwait(false);
            try
            {
                var result = await cleaner.AnalyzeAsync(entry).ConfigureAwait(false);
                if (result.FilesToDelete.Count == 0 && result.RegistryToDelete.Count == 0)
                    return;

                var (count, bytes) = await cleaner.CleanAsync(result).ConfigureAwait(false);
                Interlocked.Add(ref totalItems, count);
                Interlocked.Add(ref totalBytes, bytes);

                var sb = new StringBuilder();
                sb.AppendLine();
                sb.AppendLine(entry.Name);

                foreach (var file in result.FilesToDelete)
                    sb.AppendLine($"  {file}");

                foreach (var reg in result.RegistryToDelete)
                    sb.AppendLine($"  {reg}");

                sb.AppendLine($"  → {count} items · {ScanResult.FormatBytes(bytes)}");
                entryLogs[idx] = sb.ToString();
            }
            finally
            {
                throttle.Release();
            }
        })).ConfigureAwait(false);

        foreach (var chunk in entryLogs)
            if (chunk is not null)
                log.Append(chunk);

        log.AppendLine();
        log.AppendLine(new string('─', 60));
        log.AppendLine($"Total: {totalItems} items · {ScanResult.FormatBytes(totalBytes)}");
        log.AppendLine();

        await WriteLogAsync(log.ToString());
        await RunPostCleanTasksAsync();

        if (shutdown)
        {
            using var _ = System.Diagnostics.Process.Start("shutdown.exe", "/s /t 0");
        }

        Microsoft.UI.Xaml.Application.Current.Exit();
    }

    // Runs post-clean commands from settings, if enabled
    private static async Task RunPostCleanTasksAsync()
    {
        if (!AppSettings.Instance.PostCleanEnabled) return;

        var lines = AppSettings.Instance.PostCleanCommands
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        foreach (var line in lines)
        {
            try
            {
                using var p = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName        = "cmd.exe",
                    Arguments       = $"/c {line}",
                    UseShellExecute = false,
                    CreateNoWindow  = true
                });
                if (p is not null)
                {
                    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                    try { await p.WaitForExitAsync(cts.Token); } catch (OperationCanceledException) { }
                }
            }
            catch { }
        }
    }

    // Writes the log to a file
    private static async Task WriteLogAsync(string content)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(LogFile)!);
            await File.AppendAllTextAsync(LogFile, content);
        }
        catch { }
    }
}
