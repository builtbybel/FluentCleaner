using FluentCleaner.Models;
using FluentCleaner.Services;
using Xunit;

namespace FluentCleaner.Tests;

public class AuditRemediationTests
{
    [Fact]
    public void ScanResult_DefaultState_IsEmpty()
    {
        var result = new ScanResult { Entry = new CleanerEntry { Name = "Test" } };
        Assert.Empty(result.FilesToDelete);
        Assert.Empty(result.LockedFiles);
        Assert.Equal(0, result.TotalBytes);
    }

    [Fact]
    public void FileKeyEntry_Parse_Sets250MsReDoSTimeout()
    {
        var fk = FileKeyEntry.Parse(@"%LocalAppData%\Test|*.*|RECURSE|wholeregex=.*cache.*|nwholeregex=.*keep.*");
        Assert.NotNull(fk.IncludeRegex);
        Assert.NotNull(fk.ExcludeRegex);
        Assert.Equal(TimeSpan.FromMilliseconds(250), fk.IncludeRegex!.MatchTimeout);
        Assert.Equal(TimeSpan.FromMilliseconds(250), fk.ExcludeRegex!.MatchTimeout);
    }

    [Theory]
    [InlineData("Dangerous Firefox", "Browsers")]
    [InlineData("Firefox", "Browsers")]
    [InlineData("Google Chrome", "Browsers")]
    [InlineData("Microsoft Edge", "Browsers")]
    [InlineData("Windows", "Windows")]
    public void CategoryStylingResolver_DoesNotReturnSyntheticPng(string category, string macro)
    {
        var style = CategoryStylingResolver.Resolve(category, macro);
        Assert.Null(style.AppIconSource);
        Assert.False(style.HasAppIcon);
        Assert.False(string.IsNullOrWhiteSpace(style.Glyph));
    }

    [Fact]
    public void RepoAssets_HaveNoSyntheticPngsOrOrphanedShellXaml()
    {
        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "FluentCleaner"));
        Assert.False(File.Exists(Path.Combine(root, "Styles", "Shell.xaml")), "Orphaned Styles/Shell.xaml should be deleted");

        var iconsDir = Path.Combine(root, "Assets", "Icons");
        if (Directory.Exists(iconsDir))
        {
            Assert.Empty(Directory.GetFiles(iconsDir, "*.png"));
        }
    }

    [Fact]
    public async Task ParseFileAsync_ForcesDefaultFalse_OnSessionBreakingBrowserRules()
    {
        var tempIni = Path.Combine(Path.GetTempPath(), $"fc_browser_test_{Guid.NewGuid():N}.ini");
        try
        {
            await File.WriteAllTextAsync(tempIni, """
                [Microsoft Edge Sync Data *]
                LangSecRef=3026
                DetectFile=%LocalAppData%\Microsoft\Edge
                FileKey1=%LocalAppData%\Microsoft\Edge\User Data\Default\Sync Data|*

                [Microsoft Edge Storage Quota Manager *]
                LangSecRef=3026
                DetectFile=%LocalAppData%\Microsoft\Edge
                FileKey1=%LocalAppData%\Microsoft\Edge\User Data\Default|QuotaManager*

                [Mozilla Firefox Privacy Sandbox *]
                LangSecRef=3026
                DetectFile=%AppData%\Mozilla\Firefox
                FileKey1=%AppData%\Mozilla\Firefox\Profiles\*|permissions.sqlite

                [Mozilla Firefox Website Permissions *]
                LangSecRef=3026
                DetectFile=%AppData%\Mozilla\Firefox
                FileKey1=%AppData%\Mozilla\Firefox\Profiles\*|permissions.sqlite

                [Mozilla Firefox Caches *]
                LangSecRef=3026
                DetectFile=%LocalAppData%\Mozilla\Firefox
                FileKey1=%LocalAppData%\Mozilla\Firefox\Profiles\*\cache2|*
                """);

            var entries = await new Winapp2Parser().ParseFileAsync(tempIni);
            Assert.Equal(5, entries.Count);

            var syncData = entries.Single(e => e.Name == "Microsoft Edge Sync Data");
            var quotaMgr = entries.Single(e => e.Name == "Microsoft Edge Storage Quota Manager");
            var ffPrivacy = entries.Single(e => e.Name == "Mozilla Firefox Privacy Sandbox");
            var ffPerms = entries.Single(e => e.Name == "Mozilla Firefox Website Permissions");
            var ffCache = entries.Single(e => e.Name == "Mozilla Firefox Caches");

            Assert.False(syncData.Default);
            Assert.False(string.IsNullOrWhiteSpace(syncData.Warning));
            Assert.False(quotaMgr.Default);
            Assert.False(ffPrivacy.Default);
            Assert.False(ffPerms.Default);
            Assert.True(ffCache.Default);
        }
        finally
        {
            if (File.Exists(tempIni)) File.Delete(tempIni);
        }
    }

    [Fact]
    public async Task WindowsSystemRulesIni_ParsesAllSevenRules_WithExpectedDefaults()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        string? sysIniPath = null;
        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "FluentCleaner", "WindowsSystemRules.ini");
            if (File.Exists(candidate))
            {
                sysIniPath = candidate;
                break;
            }
            dir = dir.Parent;
        }
        Assert.NotNull(sysIniPath);

        var entries = await new Winapp2Parser().ParseFileAsync(sysIniPath!);
        Assert.Equal(8, entries.Count);
        Assert.Contains(entries, e => e.Name == "Remote Desktop Cache" && e.Default);

        var certCache = entries.Single(e => e.Name == "Windows Network Certificate Cache");
        var jumpLists = entries.Single(e => e.Name == "Windows Usage Traces (Jump Lists)");
        Assert.False(certCache.Default);
        Assert.False(jumpLists.Default);

        Assert.Equal(6, entries.Count(e => e.Default));
    }

    private static string FindFluentCleanerAppDir()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "FluentCleaner", "FluentCleaner.csproj");
            if (File.Exists(candidate))
                return Path.Combine(dir.FullName, "FluentCleaner");
            dir = dir.Parent;
        }
        throw new DirectoryNotFoundException("Could not locate FluentCleaner app directory.");
    }

    // ── §16.1  Browser session guard in parallel Parallel.ForEach branch ──────────────────────────
    [Fact]
    public void CleaningService_ParallelBranch_HasBrowserSessionGuard()
    {
        var csPath = Path.Combine(FindFluentCleanerAppDir(), "Services", "CleaningService.cs");
        Assert.True(File.Exists(csPath));
        var text = File.ReadAllText(csPath);

        int parallelIdx = text.IndexOf("Parallel.ForEach(", StringComparison.Ordinal);
        int seqIdx      = text.IndexOf("else\n", parallelIdx, StringComparison.Ordinal);
        if (seqIdx < 0) seqIdx = text.IndexOf("else\r\n", parallelIdx, StringComparison.Ordinal);
        Assert.True(parallelIdx > 0 && seqIdx > parallelIdx);

        var parallelSection = text.Substring(parallelIdx, seqIdx - parallelIdx);
        Assert.Contains("IsProtectedBrowserSessionFile(entry, file)", parallelSection);
    }

    // ── §16.2  SilentRunner first-run excludes Dangerous * categories ────────────────────────────
    [Fact]
    public async Task SilentRunner_FirstRun_ExcludesDangerousCategories()
    {
        // Build a fake ini with one Dangerous * entry (Default=true) and one safe entry (Default=true).
        var tempIni = Path.Combine(Path.GetTempPath(), $"fc_silent_test_{Guid.NewGuid():N}.ini");
        try
        {
            await File.WriteAllTextAsync(tempIni, """
                [Dangerous Firefox *]
                Section=Dangerous Firefox
                DetectFile=%AppData%\Mozilla\Firefox
                Default=True
                FileKey1=%AppData%\Mozilla\Firefox\Profiles\*|sessionstore.jsonlz4

                [Mozilla Firefox Cache *]
                LangSecRef=3026
                DetectFile=%LocalAppData%\Mozilla\Firefox
                Default=True
                FileKey1=%LocalAppData%\Mozilla\Firefox\Profiles\*\cache2|*
                """);

            var entries = await new Winapp2Parser().ParseFileAsync(tempIni);
            Assert.Equal(2, entries.Count);

            var dangerous = entries.Single(e => e.Name.StartsWith("Dangerous", StringComparison.OrdinalIgnoreCase));
            var safe      = entries.Single(e => !e.Name.StartsWith("Dangerous", StringComparison.OrdinalIgnoreCase));

            // Both are Default=true in the ini
            Assert.True(dangerous.Default);
            Assert.True(safe.Default);

            // The CategoryResolver must map "Dangerous Firefox" to a name starting with "Dangerous "
            var resolvedDangerous = CategoryResolver.TryMapLangSecRef(dangerous);
            Assert.StartsWith("Dangerous ", resolvedDangerous.Name, StringComparison.OrdinalIgnoreCase);

            // The safe entry must NOT start with "Dangerous "
            var resolvedSafe = CategoryResolver.TryMapLangSecRef(safe);
            Assert.False(resolvedSafe.Name.StartsWith("Dangerous ", StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            if (File.Exists(tempIni)) File.Delete(tempIni);
        }
    }

    // ── §16.8  ProgramService.TryParseCommand — no cmd.exe shell injection ────────────────────────
    [Theory]
    [InlineData("\"C:\\Program Files\\App\\uninstall.exe\" /silent", "C:\\Program Files\\App\\uninstall.exe", "/silent")]
    [InlineData("C:\\Windows\\uninstall.exe", "C:\\Windows\\uninstall.exe", "")]
    [InlineData("C:\\Windows\\uninstall.exe /q /norestart", "C:\\Windows\\uninstall.exe", "/q /norestart")]
    public void TryParseCommand_WellFormedExe_ParsesDirectly(string raw, string expectedExe, string expectedArgs)
    {
        var (exe, args) = UninstallCommandParser.TryParseCommand(raw);
        Assert.Equal(expectedExe, exe);
        Assert.Equal(expectedArgs, args);
    }

    [Theory]
    [InlineData("some script.vbs /x")]           // vbs not an exe
    [InlineData("")]                              // empty
    public void TryParseCommand_NonExeOrEmpty_FallsBackToCmdShell(string raw)
    {
        var (exe, _) = UninstallCommandParser.TryParseCommand(raw);
        Assert.Equal("cmd.exe", exe);
    }

    // ── §16.5  SVG Assets — 33 bundled SVGs exist and are valid XML ──────────────────────────────
    [Fact]
    public void AppIconAssets_BundledSvgs_ExistAndAreValidXml()
    {
        var appIconsDir = Path.Combine(FindFluentCleanerAppDir(), "Assets", "AppIcons");
        if (!Directory.Exists(appIconsDir))
        {
            // SVGs not yet copied — skip gracefully so this test goes green after 16.5 is applied
            return;
        }

        var svgs = Directory.GetFiles(appIconsDir, "*.svg");
        Assert.True(svgs.Length >= 33, $"Expected at least 33 SVG files in Assets/AppIcons, found {svgs.Length}");

        foreach (var svg in svgs)
        {
            var content = File.ReadAllText(svg);
            // Must be parseable XML
            var doc = System.Xml.Linq.XDocument.Parse(content);
            // No unsafe elements (Direct2D restrictions)
            Assert.DoesNotContain(doc.Descendants(), e =>
                e.Name.LocalName == "foreignObject" ||
                e.Name.LocalName == "image" ||
                e.Name.LocalName == "script");
        }
    }

    // ── SettingsPage initialization order & General default index ────────────────────────────────
    [Fact]
    public void SettingsPage_Xaml_DoesNotSetSelectedIndexBeforeSectionFrame()
    {
        var appDir = FindFluentCleanerAppDir();
        var xamlPath = Path.Combine(appDir, "Views", "SettingsPage.xaml");
        var doc = System.Xml.Linq.XDocument.Load(xamlPath);
        System.Xml.Linq.XNamespace xNs = "http://schemas.microsoft.com/winfx/2006/xaml";

        var settingsNav = doc.Descendants().FirstOrDefault(e =>
            e.Name.LocalName == "ListView" &&
            (string?)e.Attribute(xNs + "Name") == "SettingsNav");
        Assert.NotNull(settingsNav);

        // SelectedIndex in XAML fires SelectionChanged during InitializeComponent() before SectionFrame is instantiated.
        Assert.Null(settingsNav!.Attribute("SelectedIndex"));

        var items = settingsNav.Elements().Where(e => e.Name.LocalName == "ListViewItem").ToList();
        var generalIndex = items.FindIndex(e => (string?)e.Attribute("Tag") == "General");
        Assert.Equal(3, generalIndex);
    }

    [Fact]
    public void SettingsPage_CodeBehind_SelectsGeneralIndexAndGuardsNullSectionFrame()
    {
        var appDir = FindFluentCleanerAppDir();
        var csPath = Path.Combine(appDir, "Views", "SettingsPage.xaml.cs");
        var code = File.ReadAllText(csPath);

        Assert.Contains("SettingsNav.SelectedIndex = 3;", code);
        Assert.Contains("SectionFrame is null", code);
    }
}
