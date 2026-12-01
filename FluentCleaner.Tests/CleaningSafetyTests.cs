using FluentCleaner.Models;
using FluentCleaner.Services;
using Xunit;

namespace FluentCleaner.Tests;

public class CleaningSafetyTests
{
    [Fact]
    public async Task CleanDetailedAsync_LockedNonTruncateFile_IsNotTruncatedToZeroBytes()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "fc_f001_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        var lockedFile = Path.Combine(tempDir, "GPUCache_data.bin");
        var payload = new byte[128];
        Array.Fill(payload, (byte)0xAB);
        File.WriteAllBytes(lockedFile, payload);

        try
        {
            using var lockHandle = new FileStream(
                lockedFile,
                FileMode.Open,
                FileAccess.ReadWrite,
                FileShare.ReadWrite);

            var entry = new CleanerEntry
            {
                Name = "Test Electron Cache *",
                FileKeys = [FileKeyEntry.Parse($"{tempDir}|*.bin")]
            };
            var scan = new ScanResult
            {
                Entry = entry,
                TotalBytes = payload.Length,
                FilesToDelete = [lockedFile],
                FileSizes = { [lockedFile] = payload.Length }
            };

            var cleaner = new CleaningService();
            var outcome = await cleaner.CleanDetailedAsync(scan);

            Assert.True(File.Exists(lockedFile));
            Assert.Equal(payload.Length, new FileInfo(lockedFile).Length);
            Assert.Single(outcome.LockedFiles);
            Assert.Equal(0, outcome.RemovedCount);
        }
        finally
        {
            try { Directory.Delete(tempDir, recursive: true); } catch { }
        }
    }

    [Fact]
    public void TryForceDeleteOrTruncate_LockedFile_IsNotTruncatedToZeroBytes()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "fc_f001_lock_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        var lockedFile = Path.Combine(tempDir, "leveldb.ldb");
        var payload = new byte[128];
        Array.Fill(payload, (byte)0xCD);
        File.WriteAllBytes(lockedFile, payload);

        try
        {
            using var lockHandle = new FileStream(
                lockedFile,
                FileMode.Open,
                FileAccess.ReadWrite,
                FileShare.ReadWrite);

            var deleted = FileLocksmithService.TryForceDeleteOrTruncate(lockedFile, out var freedBytes);

            Assert.False(deleted);
            Assert.Equal(0, freedBytes);
            Assert.Equal(payload.Length, new FileInfo(lockedFile).Length);
        }
        finally
        {
            try { Directory.Delete(tempDir, recursive: true); } catch { }
        }
    }
}
