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
        Assert.Equal(7, entries.Count);

        var certCache = entries.Single(e => e.Name == "Windows Network Certificate Cache");
        var jumpLists = entries.Single(e => e.Name == "Windows Usage Traces (Jump Lists)");
        Assert.False(certCache.Default);
        Assert.False(jumpLists.Default);

        Assert.Equal(5, entries.Count(e => e.Default));
    }
}
