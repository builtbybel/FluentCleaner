using System;
using System.IO;

namespace FluentCleaner.Services;

/// <summary>
/// Pure helper for determining whether a previously locked file still exists on disk with non-zero bytes.
/// Truncated files (0 bytes) remain on disk as placeholders while locked, so File.Exists alone is insufficient.
/// </summary>
public static class LockedFileFilter
{
    public static bool HasNonZeroFileOnDisk(string path, out long currentSize)
    {
        currentSize = 0;
        if (string.IsNullOrWhiteSpace(path))
            return false;

        try
        {
            var fi = new FileInfo(path);
            if (!fi.Exists)
                return false;

            currentSize = fi.Length;
            return currentSize > 0;
        }
        catch
        {
            return File.Exists(path);
        }
    }
}
