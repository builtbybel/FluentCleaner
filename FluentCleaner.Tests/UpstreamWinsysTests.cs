using FluentCleaner.Models;
using FluentCleaner.Services;
using Xunit;

namespace FluentCleaner.Tests;

public class UpstreamWinsysTests
{
    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Winapp2.ini")))
                return dir.FullName;
            dir = dir.Parent;
        }
        throw new DirectoryNotFoundException("Could not locate FluentCleaner repo root.");
    }

    [Fact]
    public async Task Winapp2Parser_VolumeCacheEntry_ParsesWithoutFileOrRegKeys()
    {
        var tmp = Path.GetTempFileName();
        try
        {
            File.WriteAllText(tmp, """
                [Previous Windows Installations *]
                Section=Storage (by Windows)
                DetectOS=10.0|
                DetectFile=%SystemDrive%\Windows.old
                Default=False
                VolumeCache=Previous Installations
                """);

            var parser = new Winapp2Parser();
            var entries = await parser.ParseFileAsync(tmp);

            Assert.Single(entries);
            Assert.Equal("Previous Installations", entries[0].VolumeCache);
            var cat = CategoryResolver.TryMapLangSecRef(entries[0]);
            Assert.Equal("Storage (by Windows)", cat.Name);
            Assert.Equal(2, cat.Order);
        }
        finally
        {
            File.Delete(tmp);
        }
    }

    [Fact]
    public async Task WinsysIniFiles_ExistAndParseValidVolumeCacheEntries()
    {
        var root = FindRepoRoot();
        var winsys = Path.Combine(root, "Winsys.ini");
        var winsys2 = Path.Combine(root, "Winsys2.ini");

        Assert.True(File.Exists(winsys), "Winsys.ini must exist at repo root");
        Assert.True(File.Exists(winsys2), "Winsys2.ini must exist at repo root");

        var parser = new Winapp2Parser();
        var entries = await parser.ParseFileAsync(winsys);
        Assert.NotEmpty(entries);
        Assert.All(entries, e => Assert.False(string.IsNullOrWhiteSpace(e.VolumeCache)));
    }

    [Fact]
    public void AppPaths_UnpackagedTestHost_ResolvesToBaseDirectory()
    {
        Assert.False(AppPaths.IsPackaged);
        Assert.Equal(AppContext.BaseDirectory, AppPaths.DataDir);
        Assert.Equal(Path.Combine(AppContext.BaseDirectory, "Winapp2.ini"), AppPaths.Writable("Winapp2.ini"));
    }
}
