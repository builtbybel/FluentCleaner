namespace FluentCleaner.Models;

//what an ExcludeKey protects
public enum ExcludeType
{
    File,  // a file or pattern in one folder
    Path,  // the whole folder, subfolders included
    Reg    // registry, the file scan ignores these
}

/* one ExcludeKeyN= line
   ExcludeKey1=<TYPE>|<path>[|<filename pattern>]
   e.g. ExcludeKey1=FILE|%AppData%\Mozilla\Firefox\Profiles\|places.sqlite */
public class ExcludeKeyEntry
{
    public ExcludeType Type { get; set; }

    // %EnvVars% allowed
    public string Path { get; set; } = "";

    // "places.sqlite" or "*.db": only that file stays. null = the whole folder stays
    public string? Pattern { get; set; }

    public static ExcludeKeyEntry Parse(string value)
    {
        var parts = value.Split('|');
        var entry = new ExcludeKeyEntry();

        if (parts.Length > 0)
        {
            entry.Type = parts[0].Trim().ToUpperInvariant() switch
            {
                "FILE" => ExcludeType.File,
                "PATH" => ExcludeType.Path,
                "REG"  => ExcludeType.Reg,
                _      => ExcludeType.File
            };
        }
        if (parts.Length > 1) entry.Path    = parts[1].Trim();
        if (parts.Length > 2 && parts[2].Trim().Length > 0) entry.Pattern = parts[2].Trim();

        return entry;
    }
}
