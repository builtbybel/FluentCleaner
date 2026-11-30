using System;

namespace FluentCleaner.Services;

/// <summary>
/// Parses Windows UninstallString / QuietUninstallString command lines into (Executable, Arguments)
/// so callers can invoke the uninstaller directly without wrapping in <c>cmd.exe /c</c>.
/// </summary>
public static class UninstallCommandParser
{
    /// <summary>
    /// Splits <paramref name="raw"/> into executable path and arguments.
    /// Falls back to <c>cmd.exe /c "..."</c> only when the command is empty, malformed,
    /// or does not target a <c>.exe</c>, <c>.cmd</c>, or <c>.bat</c> executable.
    /// </summary>
    public static (string Exe, string Args) TryParseCommand(string? raw)
    {
        var trimmed = raw?.Trim() ?? "";
        if (trimmed.Length == 0) return ("cmd.exe", "");

        string exe, args;
        if (trimmed.StartsWith("\"", StringComparison.Ordinal))
        {
            var close = trimmed.IndexOf('"', 1);
            if (close < 0) return ("cmd.exe", "/c \"" + trimmed + "\"");
            exe  = trimmed.Substring(1, close - 1);
            args = trimmed.Substring(close + 1).TrimStart();
        }
        else
        {
            var space = trimmed.IndexOf(' ');
            if (space < 0) { exe = trimmed; args = ""; }
            else           { exe = trimmed.Substring(0, space); args = trimmed.Substring(space + 1).TrimStart(); }
        }

        if (!exe.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)
            && !exe.EndsWith(".cmd", StringComparison.OrdinalIgnoreCase)
            && !exe.EndsWith(".bat", StringComparison.OrdinalIgnoreCase))
        {
            return ("cmd.exe", "/c \"" + trimmed + "\"");
        }

        return (exe, args);
    }
}
