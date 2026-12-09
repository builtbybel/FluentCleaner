using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;

namespace FluentCleaner.Plugins.Apps;

/// <summary>
/// Extracts 32x32 application icons for classic Win32 programs and Microsoft Store apps
/// on a background STA thread, caching raw BGRA32 pixels in memory.
/// </summary>
internal static unsafe class AppIconService
{
    private const int IconSize = 32;
    private const uint SHGFI_ICON = 0x000000100;
    private const uint SHGFI_LARGEICON = 0x000000000;
    private const uint IMAGE_ICON = 1;
    private const uint LR_LOADFROMFILE = 0x0010;
    private const uint DI_NORMAL = 0x0003;
    private const uint DIB_RGB_COLORS = 0;
    private const uint SIIGBF_RESIZETOFIT = 0x00;
    private const uint SIIGBF_BIGGERSIZEOK = 0x01;

    private static readonly Guid IID_IShellItemImageFactory = new("bcc18b79-ba16-442f-80c4-8a59c30c463b");

    private static readonly HashSet<string> GenericHosts = new(StringComparer.OrdinalIgnoreCase)
    {
        "msiexec.exe", "rundll32.exe", "cmd.exe", "powershell.exe", "pwsh.exe", "wscript.exe", "cscript.exe"
    };

    private static readonly string[] IgnoredExeSubstrings =
    [
        "unins", "setup", "update", "crash", "helper", "daemon", "service", "report", "elevat"
    ];

    private static readonly HashSet<string> IgnoredNameTokens = new(StringComparer.OrdinalIgnoreCase)
    {
        "app", "client", "desktop", "for", "the", "and", "windows", "stable", "version", "phiên", "bản", "x64", "x86"
    };

    private static readonly HashSet<string> BroadDirectories = BuildBroadDirectories();

    private sealed record RawIcon(byte[] Pixels, int Width, int Height);

    private sealed record IconRequest(
        string Key,
        string Name,
        string IconPath,
        string InstallLocation,
        string Uninstall,
        DispatcherQueue Dispatcher,
        Action<ImageSource?> OnLoaded);

    private static readonly ConcurrentDictionary<string, RawIcon?> Cache = new(StringComparer.OrdinalIgnoreCase);
    private static readonly BlockingCollection<IconRequest> Queue = new();

    private static readonly Lazy<Thread> Worker = new(() =>
    {
        var thread = new Thread(ProcessQueue)
        {
            IsBackground = true,
            Name = "AppIconLoader"
        };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return thread;
    });

    /// <summary>
    /// Returns true if <paramref name="iconSpec"/> points to a shell item or an existing file on disk.
    /// </summary>
    public static bool HasExistingFile(string? iconSpec)
    {
        if (string.IsNullOrWhiteSpace(iconSpec)) return false;
        if (iconSpec.StartsWith("shell:AppsFolder\\", StringComparison.OrdinalIgnoreCase)) return true;
        return TryParseIconSpec(iconSpec, out var path, out _) && File.Exists(path);
    }

    /// <summary>
    /// Enqueues lazy icon extraction for <paramref name="app"/> and delivers the resulting
    /// <see cref="ImageSource"/> on <paramref name="dispatcher"/>.
    /// </summary>
    public static void RequestIcon(InstalledApp app, DispatcherQueue dispatcher, Action<ImageSource?> onLoaded)
    {
        if (app.IconPath.Length == 0 && app.InstallLocation.Length == 0 && app.Uninstall.Length == 0) return;

        var key = app.IconPath + "|" + app.InstallLocation + "|" + app.Uninstall;
        if (Cache.TryGetValue(key, out var cached))
        {
            if (cached != null) Deliver(dispatcher, cached, onLoaded);
            return;
        }

        _ = Worker.Value;
        Queue.Add(new IconRequest(key, app.Name, app.IconPath, app.InstallLocation, app.Uninstall, dispatcher, onLoaded));
    }

    private static void ProcessQueue()
    {
        foreach (var req in Queue.GetConsumingEnumerable())
        {
            try
            {
                if (!Cache.TryGetValue(req.Key, out var raw))
                {
                    raw = ExtractRawIcon(req.Name, req.IconPath, req.InstallLocation, req.Uninstall);
                    Cache[req.Key] = raw;
                }

                if (raw != null) Deliver(req.Dispatcher, raw, req.OnLoaded);
            }
            catch
            {
                // Ignore broken icon sources so one bad entry never blocks remaining rows.
            }
        }
    }

    private static void Deliver(DispatcherQueue dispatcher, RawIcon raw, Action<ImageSource?> onLoaded)
    {
        if (dispatcher.HasThreadAccess)
        {
            var bmp = CreateBitmap(raw);
            if (bmp != null) onLoaded(bmp);
            return;
        }

        dispatcher.TryEnqueue(() =>
        {
            var bmp = CreateBitmap(raw);
            if (bmp != null) onLoaded(bmp);
        });
    }

    private static WriteableBitmap? CreateBitmap(RawIcon raw)
    {
        try
        {
            var bmp = new WriteableBitmap(raw.Width, raw.Height);
            using var stream = bmp.PixelBuffer.AsStream();
            stream.Write(raw.Pixels, 0, raw.Pixels.Length);
            return bmp;
        }
        catch
        {
            return null;
        }
    }

    private static RawIcon? ExtractRawIcon(string name, string iconPath, string installLocation, string uninstall)
    {
        if (iconPath.StartsWith("shell:AppsFolder\\", StringComparison.OrdinalIgnoreCase))
            return TryExtractFromShellItem(iconPath, IconSize);

        if (TryParseIconSpec(iconPath, out var parsedPath, out var parsedIndex) && File.Exists(parsedPath))
            return ExtractFromFile(parsedPath, parsedIndex);

        if (TryFindIconInDirectory(installLocation, name) is { } installDirTarget)
            return ExtractFromFile(installDirTarget, 0);

        var uninstallExe = TryExtractExeFromUninstall(uninstall, includeGenericHosts: true);
        if (uninstallExe != null && string.IsNullOrWhiteSpace(installLocation))
        {
            var uninstDir = Path.GetDirectoryName(uninstallExe);
            if (TryFindIconInDirectory(uninstDir, name) is { } uninstDirTarget)
                return ExtractFromFile(uninstDirTarget, 0);
        }

        if (TryExtractExeFromUninstall(uninstall, includeGenericHosts: false) is { } fallbackExe)
            return ExtractFromFile(fallbackExe, 0);

        return null;
    }

    private static RawIcon? ExtractFromFile(string filePath, int index)
    {
        var ext = Path.GetExtension(filePath);
        if (ext.Equals(".png", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".jpg", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".jpeg", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".bmp", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".webp", StringComparison.OrdinalIgnoreCase))
        {
            return TryExtractFromShellItem(filePath, IconSize);
        }

        // MSI ProductIcon caches are often extensionless raw .ico files (magic 00 00 01 00).
        if (ext.Equals(".ico", StringComparison.OrdinalIgnoreCase) || (ext.Length == 0 && IsIcoFile(filePath)))
        {
            var loaded = LoadImageW(0, filePath, IMAGE_ICON, IconSize, IconSize, LR_LOADFROMFILE);
            if (loaded != 0)
            {
                try { return HIconToRawIcon(loaded, IconSize); }
                finally { DestroyIcon(loaded); }
            }
        }

        if (PrivateExtractIconsW(filePath, index, IconSize, IconSize, out var hIcon, out _, 1, 0) > 0 && hIcon != 0)
        {
            try { return HIconToRawIcon(hIcon, IconSize); }
            finally { DestroyIcon(hIcon); }
        }

        if (index == 0 && TryExtractFromShellItem(filePath, IconSize) is { } shellBitmap)
            return shellBitmap;

        // Avoid SHGetFileInfoW on extensionless files, which returns a blank generic document icon.
        if (ext.Length > 0)
        {
            var shfi = new SHFILEINFOW();
            if (SHGetFileInfoW(filePath, 0, ref shfi, (uint)sizeof(SHFILEINFOW), SHGFI_ICON | SHGFI_LARGEICON) != 0
                && shfi.hIcon != 0)
            {
                try { return HIconToRawIcon(shfi.hIcon, IconSize); }
                finally { DestroyIcon(shfi.hIcon); }
            }
        }

        return null;
    }

    private static bool IsIcoFile(string path)
    {
        try
        {
            using var fs = File.OpenRead(path);
            Span<byte> header = stackalloc byte[4];
            return fs.Read(header) == 4
                && header[0] == 0 && header[1] == 0 && header[2] == 1 && header[3] == 0;
        }
        catch
        {
            return false;
        }
    }

    private static string? TryFindIconInDirectory(string? dir, string appName)
    {
        if (string.IsNullOrWhiteSpace(dir)) return null;

        string normalized;
        try
        {
            var expanded = Environment.ExpandEnvironmentVariables(dir.Trim().Trim('"'));
            normalized = Path.GetFullPath(expanded).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }
        catch
        {
            return null;
        }

        if (!Directory.Exists(normalized)) return null;

        var root = Path.GetPathRoot(normalized)?.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        if (string.Equals(normalized, root, StringComparison.OrdinalIgnoreCase) || BroadDirectories.Contains(normalized))
            return null;

        try
        {
            string? fallbackIco = null;
            var exeCandidates = new List<string>();

            foreach (var file in Directory.EnumerateFiles(normalized))
            {
                var fileName = Path.GetFileName(file);
                var ext = Path.GetExtension(fileName);

                if (ext.Equals(".ico", StringComparison.OrdinalIgnoreCase))
                {
                    if (fileName.Contains("unins", StringComparison.OrdinalIgnoreCase)) continue;
                    if (fileName.Equals("app.ico", StringComparison.OrdinalIgnoreCase)) return file;
                    fallbackIco ??= file;
                }
                else if (ext.Equals(".exe", StringComparison.OrdinalIgnoreCase))
                {
                    if (GenericHosts.Contains(fileName)) continue;
                    var stem = Path.GetFileNameWithoutExtension(fileName);
                    if (IgnoredExeSubstrings.Any(bad => stem.Contains(bad, StringComparison.OrdinalIgnoreCase))) continue;
                    exeCandidates.Add(file);
                }
            }

            if (fallbackIco != null) return fallbackIco;
            if (exeCandidates.Count == 0) return null;

            var tokens = appName.Split([' ', '-', '_', '.', '(', ')', '[', ']'], StringSplitOptions.RemoveEmptyEntries)
                .Where(t => t.Length >= 3 && !IgnoredNameTokens.Contains(t))
                .ToList();

            foreach (var token in tokens)
            {
                var match = exeCandidates.FirstOrDefault(e =>
                    Path.GetFileNameWithoutExtension(e).Contains(token, StringComparison.OrdinalIgnoreCase));
                if (match != null) return match;
            }

            return exeCandidates[0];
        }
        catch
        {
            return null;
        }
    }

    private static HashSet<string> BuildBroadDirectories()
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        Environment.SpecialFolder[] folders =
        [
            Environment.SpecialFolder.Windows,
            Environment.SpecialFolder.System,
            Environment.SpecialFolder.SystemX86,
            Environment.SpecialFolder.ProgramFiles,
            Environment.SpecialFolder.ProgramFilesX86,
            Environment.SpecialFolder.LocalApplicationData,
            Environment.SpecialFolder.ApplicationData,
            Environment.SpecialFolder.CommonApplicationData,
            Environment.SpecialFolder.UserProfile
        ];

        foreach (var folder in folders)
        {
            var path = Environment.GetFolderPath(folder);
            if (!string.IsNullOrEmpty(path))
                set.Add(path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
        }
        return set;
    }

    private static bool TryParseIconSpec(string spec, out string path, out int index)
    {
        path = "";
        index = 0;
        if (string.IsNullOrWhiteSpace(spec)) return false;

        var expanded = Environment.ExpandEnvironmentVariables(spec.Trim());
        var comma = expanded.LastIndexOf(',');
        if (comma > 0)
        {
            var suffix = expanded.Substring(comma + 1).Trim().Trim('"');
            if (int.TryParse(suffix, out var parsed))
            {
                index = parsed;
                expanded = expanded.Substring(0, comma);
            }
        }

        path = expanded.Trim().Trim('"');
        return path.Length > 0;
    }

    private static string? TryExtractExeFromUninstall(string uninstall, bool includeGenericHosts)
    {
        if (string.IsNullOrWhiteSpace(uninstall)) return null;

        var expanded = Environment.ExpandEnvironmentVariables(uninstall.Trim());
        string? candidate = null;

        if (expanded.StartsWith('"'))
        {
            var close = expanded.IndexOf('"', 1);
            if (close > 1)
            {
                var quoted = expanded.Substring(1, close - 1);
                if (File.Exists(quoted)) candidate = quoted;
            }
        }
        else
        {
            var searchFrom = 0;
            while (searchFrom < expanded.Length)
            {
                var hit = expanded.IndexOf(".exe", searchFrom, StringComparison.OrdinalIgnoreCase);
                if (hit < 0) break;

                var end = hit + 4;
                if (end == expanded.Length || char.IsWhiteSpace(expanded[end]))
                {
                    var probe = expanded.Substring(0, end).Trim();
                    if (File.Exists(probe))
                    {
                        candidate = probe;
                        break;
                    }
                }
                searchFrom = hit + 4;
            }
        }

        if (candidate == null) return null;
        return !includeGenericHosts && GenericHosts.Contains(Path.GetFileName(candidate)) ? null : candidate;
    }

    private static RawIcon? TryExtractFromShellItem(string parsingName, int size)
    {
        if (SHCreateItemFromParsingName(parsingName, 0, in IID_IShellItemImageFactory, out var factory) != 0
            || factory == 0)
        {
            return null;
        }

        try
        {
            var vtable = *(nint**)factory;
            var getImage = (delegate* unmanaged[Stdcall]<nint, SIZE, uint, out nint, int>)vtable[3];
            var requested = new SIZE { cx = size, cy = size };

            if (getImage(factory, requested, SIIGBF_RESIZETOFIT, out var hBitmap) != 0 || hBitmap == 0)
            {
                if (getImage(factory, requested, SIIGBF_BIGGERSIZEOK, out hBitmap) != 0 || hBitmap == 0)
                    return null;
            }

            try { return HBitmapToRawIcon(hBitmap); }
            finally { DeleteObject(hBitmap); }
        }
        finally
        {
            var vtable = *(nint**)factory;
            var release = (delegate* unmanaged[Stdcall]<nint, uint>)vtable[2];
            _ = release(factory);
        }
    }

    private static RawIcon? HBitmapToRawIcon(nint hBitmap)
    {
        if (GetObjectW(hBitmap, sizeof(BITMAP), out var bm) == 0 || bm.bmWidth <= 0 || bm.bmHeight == 0)
            return null;

        var width = bm.bmWidth;
        var height = Math.Abs(bm.bmHeight);
        var pixels = new byte[width * height * 4];
        var bmi = CreateTopDownBmi(width, height);

        var hdc = GetDC(0);
        if (hdc == 0) return null;
        try
        {
            fixed (byte* pPixels = pixels)
            {
                if (GetDIBits(hdc, hBitmap, 0, (uint)height, pPixels, ref bmi, DIB_RGB_COLORS) == 0)
                    return null;
            }
        }
        finally
        {
            ReleaseDC(0, hdc);
        }

        NormalizePremultipliedBgra(pixels);
        return new RawIcon(pixels, width, height);
    }

    private static RawIcon? HIconToRawIcon(nint hIcon, int size)
    {
        var hdcScreen = GetDC(0);
        if (hdcScreen == 0) return null;

        var hdcMem = CreateCompatibleDC(hdcScreen);
        if (hdcMem == 0)
        {
            ReleaseDC(0, hdcScreen);
            return null;
        }

        var bmi = CreateTopDownBmi(size, size);
        var hBitmap = CreateDIBSection(hdcMem, ref bmi, DIB_RGB_COLORS, out var bits, 0, 0);
        if (hBitmap == 0 || bits == 0)
        {
            if (hBitmap != 0) DeleteObject(hBitmap);
            DeleteDC(hdcMem);
            ReleaseDC(0, hdcScreen);
            return null;
        }

        var oldObj = SelectObject(hdcMem, hBitmap);
        try
        {
            var byteCount = size * size * 4;
            var span = new Span<byte>((void*)bits, byteCount);
            span.Clear();

            if (!DrawIconEx(hdcMem, 0, 0, hIcon, size, size, 0, 0, DI_NORMAL))
                return null;
            _ = GdiFlush();

            var black = span.ToArray();
            if (HasAnyAlpha(black))
            {
                NormalizePremultipliedBgra(black);
                return new RawIcon(black, size, size);
            }

            // Legacy masked icons leave alpha = 0; compare against white background to recover mask.
            span.Fill(0xFF);
            if (!DrawIconEx(hdcMem, 0, 0, hIcon, size, size, 0, 0, DI_NORMAL))
                return null;
            _ = GdiFlush();

            var white = span.ToArray();
            for (var i = 0; i < byteCount; i += 4)
            {
                var diffB = Math.Clamp(white[i] - black[i], 0, 255);
                var diffG = Math.Clamp(white[i + 1] - black[i + 1], 0, 255);
                var diffR = Math.Clamp(white[i + 2] - black[i + 2], 0, 255);
                var alpha = (byte)(255 - Math.Max(diffB, Math.Max(diffG, diffR)));
                black[i + 3] = alpha;
                if (alpha == 0)
                {
                    black[i] = 0;
                    black[i + 1] = 0;
                    black[i + 2] = 0;
                }
                else if (black[i] > alpha || black[i + 1] > alpha || black[i + 2] > alpha)
                {
                    black[i] = Math.Min(black[i], alpha);
                    black[i + 1] = Math.Min(black[i + 1], alpha);
                    black[i + 2] = Math.Min(black[i + 2], alpha);
                }
            }

            return new RawIcon(black, size, size);
        }
        finally
        {
            SelectObject(hdcMem, oldObj);
            DeleteObject(hBitmap);
            DeleteDC(hdcMem);
            ReleaseDC(0, hdcScreen);
        }
    }

    private static bool HasAnyAlpha(byte[] pixels)
    {
        for (var i = 3; i < pixels.Length; i += 4)
            if (pixels[i] != 0) return true;
        return false;
    }

    private static void NormalizePremultipliedBgra(byte[] pixels)
    {
        var hasAlpha = false;
        var needsPremultiply = false;

        for (var i = 0; i < pixels.Length; i += 4)
        {
            var a = pixels[i + 3];
            if (a != 0) hasAlpha = true;
            if (pixels[i] > a || pixels[i + 1] > a || pixels[i + 2] > a)
                needsPremultiply = true;
        }

        if (!hasAlpha)
        {
            for (var i = 3; i < pixels.Length; i += 4)
                pixels[i] = 255;
            return;
        }

        if (!needsPremultiply) return;

        for (var i = 0; i < pixels.Length; i += 4)
        {
            var a = pixels[i + 3];
            if (a == 0)
            {
                pixels[i] = 0;
                pixels[i + 1] = 0;
                pixels[i + 2] = 0;
            }
            else if (a < 255)
            {
                pixels[i] = (byte)((pixels[i] * a + 127) / 255);
                pixels[i + 1] = (byte)((pixels[i + 1] * a + 127) / 255);
                pixels[i + 2] = (byte)((pixels[i + 2] * a + 127) / 255);
            }
        }
    }

    private static BITMAPINFO CreateTopDownBmi(int width, int height) => new()
    {
        bmiHeader = new BITMAPINFOHEADER
        {
            biSize = (uint)sizeof(BITMAPINFOHEADER),
            biWidth = width,
            biHeight = -height,
            biPlanes = 1,
            biBitCount = 32,
            biCompression = 0
        }
    };

    [StructLayout(LayoutKind.Sequential)]
    private struct SIZE
    {
        public int cx;
        public int cy;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct BITMAP
    {
        public int bmType;
        public int bmWidth;
        public int bmHeight;
        public int bmWidthBytes;
        public ushort bmPlanes;
        public ushort bmBitsPixel;
        public nint bmBits;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct BITMAPINFOHEADER
    {
        public uint biSize;
        public int biWidth;
        public int biHeight;
        public ushort biPlanes;
        public ushort biBitCount;
        public uint biCompression;
        public uint biSizeImage;
        public int biXPelsPerMeter;
        public int biYPelsPerMeter;
        public uint biClrUsed;
        public uint biClrImportant;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct BITMAPINFO
    {
        public BITMAPINFOHEADER bmiHeader;
        public uint bmiColors;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct SHFILEINFOW
    {
        public nint hIcon;
        public int iIcon;
        public uint dwAttributes;
        public fixed char szDisplayName[260];
        public fixed char szTypeName[80];
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHCreateItemFromParsingName(
        string pszPath, nint pbc, in Guid riid, out nint ppv);

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern nint SHGetFileInfoW(
        string pszPath, uint dwFileAttributes, ref SHFILEINFOW psfi, uint cbFileInfo, uint uFlags);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern uint PrivateExtractIconsW(
        string szFileName, int nIconIndex, int cxIcon, int cyIcon,
        out nint phicon, out uint piconid, uint nIcons, uint flags);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern nint LoadImageW(
        nint hInst, string name, uint type, int cx, int cy, uint fuLoad);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DrawIconEx(
        nint hdc, int xLeft, int yTop, nint hIcon,
        int cxWidth, int cyWidth, uint istepIfAniCur, nint hbrFlickerFreeDraw, uint diFlags);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DestroyIcon(nint hIcon);

    [DllImport("user32.dll")]
    private static extern nint GetDC(nint hWnd);

    [DllImport("user32.dll")]
    private static extern int ReleaseDC(nint hWnd, nint hDC);

    [DllImport("gdi32.dll")]
    private static extern nint CreateCompatibleDC(nint hdc);

    [DllImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DeleteDC(nint hdc);

    [DllImport("gdi32.dll")]
    private static extern nint SelectObject(nint hdc, nint h);

    [DllImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DeleteObject(nint ho);

    [DllImport("gdi32.dll")]
    private static extern int GetObjectW(nint h, int c, out BITMAP pv);

    [DllImport("gdi32.dll")]
    private static extern int GetDIBits(
        nint hdc, nint hbm, uint start, uint cLines, void* lpvBits, ref BITMAPINFO lpbmi, uint usage);

    [DllImport("gdi32.dll")]
    private static extern nint CreateDIBSection(
        nint hdc, ref BITMAPINFO pbmi, uint usage, out nint ppvBits, nint hSection, uint offset);

    [DllImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GdiFlush();
}
