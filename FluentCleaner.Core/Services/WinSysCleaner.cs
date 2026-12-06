using FluentCleaner.Models;
using Microsoft.Win32;
using System.Runtime.InteropServices;
using System.Security.Principal;
#if NET
using System.Runtime.InteropServices.Marshalling;
#endif

namespace FluentCleaner.Services;

/* Winsys.ini, the stuff a normal delete can't touch.
   Windows.old & co. belong to TrustedInstaller, deleting them ourselves goes nowhere. So we don't.
   We ring the same doorbell cleanmgr, Settings > Storage and Storage Sense ring: the COM handlers
   under HKLM\...\Explorer\VolumeCaches. InitializeEx, GetSpaceUsed for the real size, Purge to clean,
   Deactivate. Windows does the actual work, we just ask.
   Good to know: handlers want an STA thread. Without admin the system ones all answer 0 bytes, that's
   why Winsys.ini is only loaded elevated. Interop is in here twice: Modern (NativeAOT) needs
   source-generated COM, Classic (net48 via netstandard2.0) gets the good old [ComImport].

   Honest bit:I didnt figure this out on my own. First try was cleanmgr /sagerun, which popped up its
   own window and couldn't even tell me sizes. Then I remembered Comet by thebookisclosed, a Disk Cleanup
   remake that talked to these handlers years before me. https://github.com/thebookisclosed/Comet
   Comet (c) thebookisclosed. No code copied, but the STA thread, the InitializeEx > Initialize fallback
   for the old v1 handlers and the GetSpaceUsed/Purge order, all learned there.Thanks, mate!*/
public static partial class WinSysCleaner
{
    private const string Handlers = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\VolumeCaches\";
    internal const int E_ABORT = unchecked((int)0x80004004);
    private const int STG_E_NOMOREFILES = unchecked((int)0x80030012);   // "done", not an error

    private static readonly string Drive = Path.GetPathRoot(Environment.SystemDirectory)!;   // "C:\"
    // without admin the system handlers all report 0, so AppSettings doesn't even load Winsys.ini (same as Windows hiding them until "Cleanup system files")
    public static readonly bool IsElevated =
        new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);

    // Store package: Update Cleanup runs 2+ minutes and gives back 0, even as admin. it needs the component
    // store service (CBS) and that won't talk to a process with package identity. tested Dec 2026, ZIP: 199 MB in 1.4 s
    private static readonly string[] NotInPackage = ["Update Cleanup"];
    private static readonly bool InPackage = DetectPackage();

    public static bool Works(string handler) =>
        !(InPackage && NotInPackage.Contains(handler, StringComparer.OrdinalIgnoreCase));

    // not packaged = APPMODEL_ERROR_NO_PACKAGE (15700). Classic and old Windows: no such API, so not packaged
    private static bool DetectPackage()
    {
        try { uint len = 0; return GetCurrentPackageFullName(ref len, IntPtr.Zero) != 15700; }
        catch { return false; }
    }

    [DllImport("kernel32.dll")]
    private static extern int GetCurrentPackageFullName(ref uint length, IntPtr name);

    // One line stands for the whole handler, so list, size column and clean treat it like any entry.
    // Nothing to free = no line, the entry drops out like an empty Winapp2 one.
    public static ScanResult Analyze(CleanerEntry entry, CancellationToken token)
    {
        var result = new ScanResult { Entry = entry };
        long size = OnSta(() => Run(entry.VolumeCache!, purge: false, token));
        if (size <= 0) return result;
        result.TotalBytes = size;
        result.FilesToDelete.Add(entry.VolumeCache!);
        result.FileSizes[entry.VolumeCache!] = size;
        return result;
    }

    // no admin check here: the system handlers (Winsys.ini) are only loaded elevated anyway,
    // and the everyday ones (Winsys2.ini) clean fine without
    public static (int count, long bytes) Clean(ScanResult result, IProgress<string>? progress, CancellationToken token)
    {
        var name = result.Entry.Name;
        progress?.Report(name);

        // live percent like cleanmgr, from the handler's own PurgeProgress. Only on change,
        // some handlers call it thousands of times and every report is a trip to the UI thread.
        int last = -1;
        Action<long, long>? onPurge = progress is null ? null : (done, total) =>
        {
            int pct = total > 0 ? (int)Math.Min(100, done * 100 / total) : 0;
            if (pct == last) return;
            last = pct;
            progress.Report($"{name}  {pct} %");
        };

        long freed = OnSta(() => Run(result.Entry.VolumeCache!, purge: true, token, onPurge));
        return freed > 0 ? (1, freed) : (0, 0);
    }

    // bytes the handler reports (scan) or frees (purge); 0 if it's missing, refuses or fails
    private static long Run(string name, bool purge, CancellationToken token, Action<long, long>? onPurge = null)
    {
        using var key = Registry.LocalMachine.OpenSubKey(Handlers + name);
        if (key?.GetValue(null) is not string clsid) return 0;
        var com = Create(new Guid(clsid));
        if (com is not IEmptyVolumeCache cache) { if (com is not null) Release(com); return 0; }
        var callback = new VolumeCacheCallBack(token, onPurge);
        try
        {
            // newer handlers take InitializeEx, older ones (Update Cleanup, Defender) only Initialize
            var regKey = key.Handle.DangerousGetHandle();
            IntPtr displayName, description, buttonText = IntPtr.Zero;
            int hr = com is IEmptyVolumeCache2 ex
                ? ex.InitializeEx(regKey, Drive, name, out displayName, out description, out buttonText, out _)
                : cache.Initialize(regKey, Drive, out displayName, out description, out _);
            Marshal.FreeCoTaskMem(displayName); Marshal.FreeCoTaskMem(description); Marshal.FreeCoTaskMem(buttonText);
            if (hr != 0) return 0;   // S_FALSE included: the handler has nothing to do here

            if (cache.GetSpaceUsed(out long used, callback) < 0 || used <= 0) return 0;
            if (!purge) return used;

            hr = cache.Purge(used, callback);
            token.ThrowIfCancellationRequested();
            return hr >= 0 || hr == STG_E_NOMOREFILES ? used : 0;
        }
        finally
        {
            try { cache.Deactivate(out _); } catch { }
            Release(com);
        }
    }

    // handlers expect a single-threaded apartment; cancel gets through, any other failure = 0
    private static long OnSta(Func<long> work)
    {
        long result = 0;
        Exception? error = null;
        var thread = new Thread(() => { try { result = work(); } catch (Exception e) { error = e; } });
        thread.SetApartmentState(ApartmentState.STA);
        // background, or closing the window mid scan keeps FCleaner.exe alive until the handler is done (#256)
        thread.IsBackground = true;
        thread.Start();
        thread.Join();
        if (error is OperationCanceledException cancelled) throw cancelled;
        return result;
    }

#if NET
    private static readonly StrategyBasedComWrappers Wrappers = new();
    private static readonly Guid IID_IUnknown = new("00000000-0000-0000-C000-000000000046");

    [LibraryImport("ole32.dll")]
    private static partial int CoCreateInstance(in Guid clsid, IntPtr outer, uint context, in Guid iid, out IntPtr instance);

    // plain IUnknown, the casts in Run ask the object which of the two interfaces it has
    private static object? Create(Guid clsid)
    {
        const uint CLSCTX_INPROC_SERVER = 0x1, CLSCTX_LOCAL_SERVER = 0x4;
        if (CoCreateInstance(clsid, IntPtr.Zero, CLSCTX_INPROC_SERVER | CLSCTX_LOCAL_SERVER, IID_IUnknown, out var ptr) < 0)
            return null;
        try { return Wrappers.GetOrCreateObjectForComInstance(ptr, CreateObjectFlags.UniqueInstance); }
        catch { return null; }
        finally { Marshal.Release(ptr); }
    }

    private static void Release(object com) => (com as ComObject)?.FinalRelease();
#else
    private static object? Create(Guid clsid)
    {
        try { return Activator.CreateInstance(Type.GetTypeFromCLSID(clsid)!); }
        catch { return null; }
    }

    private static void Release(object com) { if (Marshal.IsComObject(com)) Marshal.FinalReleaseComObject(com); }
#endif
}

// --- COM contract from emptyvc.h ---------------------------------------------------
// Both written flat: IEmptyVolumeCache2 repeats the five IEmptyVolumeCache methods and adds
// InitializeEx last, same vtable order as the inherited original.

#if NET
[GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16)]
#else
[ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
#endif
[Guid("8FCE5227-04DA-11d1-A004-00805F8ABE06")]
public partial interface IEmptyVolumeCache
{
    [PreserveSig] int Initialize(IntPtr regKey, [MarshalAs(UnmanagedType.LPWStr)] string volume, out IntPtr displayName, out IntPtr description, out uint flags);
    [PreserveSig] int GetSpaceUsed(out long spaceUsed, IEmptyVolumeCacheCallBack callback);
    [PreserveSig] int Purge(long spaceToFree, IEmptyVolumeCacheCallBack callback);
    [PreserveSig] int ShowProperties(IntPtr hwnd);
    [PreserveSig] int Deactivate(out uint flags);
}

#if NET
[GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16)]
#else
[ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
#endif
[Guid("02b7e3ba-4db3-11d2-b2d9-00c04f8eec8c")]
public partial interface IEmptyVolumeCache2
{
    [PreserveSig] int Initialize(IntPtr regKey, [MarshalAs(UnmanagedType.LPWStr)] string volume, out IntPtr displayName, out IntPtr description, out uint flags);
    [PreserveSig] int GetSpaceUsed(out long spaceUsed, IEmptyVolumeCacheCallBack callback);
    [PreserveSig] int Purge(long spaceToFree, IEmptyVolumeCacheCallBack callback);
    [PreserveSig] int ShowProperties(IntPtr hwnd);
    [PreserveSig] int Deactivate(out uint flags);
    [PreserveSig] int InitializeEx(IntPtr regKey, [MarshalAs(UnmanagedType.LPWStr)] string volume, [MarshalAs(UnmanagedType.LPWStr)] string keyName,
                                   out IntPtr displayName, out IntPtr description, out IntPtr buttonText, out uint flags);
}

#if NET
[GeneratedComInterface]
#else
[ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
#endif
[Guid("6E793361-73C6-11D0-8469-00AA00442901")]
public partial interface IEmptyVolumeCacheCallBack
{
    [PreserveSig] int ScanProgress(long spaceUsed, uint flags, IntPtr status);
    [PreserveSig] int PurgeProgress(long spaceFreed, long spaceToFree, uint flags, IntPtr status);
}

// Some handlers crash without a callback. Returning E_ABORT is how a cancel reaches them.
#if NET
[GeneratedComClass]
#else
[ComVisible(true), ClassInterface(ClassInterfaceType.None)]
#endif
public sealed partial class VolumeCacheCallBack : IEmptyVolumeCacheCallBack
{
    private readonly CancellationToken _token;
    private readonly Action<long, long>? _onPurge;   // freed, total
    public VolumeCacheCallBack(CancellationToken token, Action<long, long>? onPurge = null) { _token = token; _onPurge = onPurge; }

    public int ScanProgress(long spaceUsed, uint flags, IntPtr status) => _token.IsCancellationRequested ? WinSysCleaner.E_ABORT : 0;
    public int PurgeProgress(long spaceFreed, long spaceToFree, uint flags, IntPtr status)
    {
        _onPurge?.Invoke(spaceFreed, spaceToFree);
        return _token.IsCancellationRequested ? WinSysCleaner.E_ABORT : 0;
    }
}
