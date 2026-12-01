using FluentCleaner.Services;
using Xunit;

namespace FluentCleaner.Tests;

public class FileLocksmithFilterTests
{
    [Fact]
    public void HasNonZeroFileOnDisk_TruncatedZeroByteFile_ReturnsFalse()
    {
        var tmp = Path.GetTempFileName();
        try
        {
            File.WriteAllBytes(tmp, new byte[1024]);
            Assert.True(LockedFileFilter.HasNonZeroFileOnDisk(tmp, out long beforeSize));
            Assert.Equal(1024, beforeSize);

            // Simulate CleaningService.TryTruncateFile (length -> 0, file still exists)
            using (var fs = new FileStream(tmp, FileMode.Open, FileAccess.Write, FileShare.ReadWrite))
                fs.SetLength(0);

            Assert.True(File.Exists(tmp));
            Assert.False(LockedFileFilter.HasNonZeroFileOnDisk(tmp, out long afterSize));
            Assert.Equal(0, afterSize);
        }
        finally
        {
            if (File.Exists(tmp)) File.Delete(tmp);
        }
    }

    [Fact]
    public void HasNonZeroFileOnDisk_MissingFile_ReturnsFalse()
    {
        var missing = Path.Combine(Path.GetTempPath(), $"missing_{Guid.NewGuid():N}.tmp");
        Assert.False(LockedFileFilter.HasNonZeroFileOnDisk(missing, out long size));
        Assert.Equal(0, size);
    }
}
