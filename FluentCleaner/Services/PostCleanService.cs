using FluentCleaner.Models;
using System.Diagnostics;

namespace FluentCleaner.Services;

// What happens after a clean run: the line in Settings > History and the user's own commands from
// Settings > Post-clean. Used by the Cleaner page and the silent /AUTO run, so both behave the same.
public static class PostCleanService
{
    private const int MaxHistory = 50;

    // One line in the history; past 50 the oldest drops out.
    public static void RecordHistory(long freedBytes, int removed)
    {
        var s = AppSettings.Instance;
        if (!s.CleanHistoryEnabled || freedBytes <= 0) return;
        s.CleanHistory.Add(new CleanHistoryEntry(DateTime.Now, freedBytes, removed));
        while (s.CleanHistory.Count > MaxHistory) s.CleanHistory.RemoveAt(0);
        s.Save();
    }

    // One command per line, each through cmd so pipes and && work. A broken command never crashes the app.
    // timeout: /AUTO runs unattended, so a hanging command can't hold up the shutdown after it.
    public static async Task RunTasksAsync(TimeSpan? timeout = null, CancellationToken token = default)
    {
        if (!AppSettings.Instance.PostCleanEnabled) return;

        var lines = AppSettings.Instance.PostCleanCommands
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        foreach (var line in lines)
        {
            token.ThrowIfCancellationRequested();
            try
            {
                using var p = Process.Start(new ProcessStartInfo("cmd.exe", $"/c {line}")
                {
                    UseShellExecute = false,
                    CreateNoWindow  = true
                });
                if (p is null) continue;

                using var cts = timeout is { } t
                    ? CancellationTokenSource.CreateLinkedTokenSource(token)
                    : CancellationTokenSource.CreateLinkedTokenSource(token);
                if (timeout is { } limit) cts.CancelAfter(limit);
                await p.WaitForExitAsync(cts.Token);
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
            catch { }   // broken command or timed out: on to the next one
        }
    }
}
