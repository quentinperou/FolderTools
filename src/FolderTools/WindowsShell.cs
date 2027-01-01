using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Windows;
using System.Windows.Interop;
using FolderTools.Core;

namespace FolderTools;

/// <summary>What the app asks of Windows: recycle bin, File Explorer, administrator rights.</summary>
public static class WindowsShell
{
    private const int ErrorCancelled = 1223; // UAC prompt declined

    public static bool IsElevated { get; } = new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);

    /// <summary>
    /// Starts the app again as administrator, on the same folder. Returns false if the UAC prompt was declined.
    /// </summary>
    public static bool RestartAsAdministrator(LaunchRequest request)
    {
        try
        {
            Process.Start(new ProcessStartInfo(Environment.ProcessPath!, request.ToArguments())
            {
                UseShellExecute = true,
                Verb = "runas",
            })?.Dispose();
            return true;
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == ErrorCancelled)
        {
            return false;
        }
    }

    public static void OpenInExplorer(string folder) =>
        Process.Start(new ProcessStartInfo("explorer.exe", LaunchRequest.QuotePath(folder)) { UseShellExecute = true })?.Dispose();

    /// <summary>Opens the folder of a file in File Explorer, with the file selected.</summary>
    public static void ShowInExplorer(string file) =>
        Process.Start(new ProcessStartInfo("explorer.exe", "/select," + LaunchRequest.QuotePath(file)) { UseShellExecute = true })?.Dispose();

    /// <summary>Opens a file with its default program, like a double-click in File Explorer.</summary>
    public static void Open(string file)
    {
        try
        {
            Process.Start(new ProcessStartInfo(file) { UseShellExecute = true })?.Dispose();
        }
        catch (Win32Exception)
        {
            // No program for this kind of file, or the user cancelled the "open with" prompt: nothing to report.
        }
    }

    /// <summary>
    /// Sends one folder or file to the recycle bin, with File Explorer's own progress and error dialogs (a big folder
    /// may take a while; a locked file is explained by Windows). Returns true when it is gone. On a drive without
    /// recycle bin it is deleted for good, whatever the flags: see <see cref="HasRecycleBin"/>.
    /// </summary>
    public static bool RecycleWithDialogs(string path, Window owner)
    {
        Recycle([path], new WindowInteropHelper(owner).Handle,
            FileOperationFlags.AllowUndo | FileOperationFlags.NoConfirmation | FileOperationFlags.WantNukeWarning);
        return !System.IO.Directory.Exists(path) && !System.IO.File.Exists(path);
    }

    /// <summary>
    /// Whether what is deleted from there goes to a recycle bin: not on network drives and USB sticks, where Windows
    /// deletes for good without a word (FOF_WANTNUKEWARNING shows nothing along with FOF_NOCONFIRMATION). Files are
    /// never recycled without asking this first.
    /// </summary>
    public static bool HasRecycleBin(string path)
    {
        string root = System.IO.Path.GetPathRoot(System.IO.Path.GetFullPath(path)) ?? "";
        if (root.StartsWith(@"\\", StringComparison.Ordinal) || new System.IO.DriveInfo(root).DriveType != System.IO.DriveType.Fixed)
            return false;
        var info = new SHQUERYRBINFO { cbSize = Marshal.SizeOf<SHQUERYRBINFO>() };
        return SHQueryRecycleBin(root, ref info) == 0;
    }

    /// <summary>Without recycle bin there, asks before deleting for good; true to go on.</summary>
    public static bool AskIfNoRecycleBin(string path, Window owner) =>
        HasRecycleBin(path)
        || MessageBox.Show(owner, Strings.Get("NoRecycleBin") + Environment.NewLine + Environment.NewLine + Strings.Get("NoRecycleBinContinue"),
            owner.Title, MessageBoxButton.OKCancel, MessageBoxImage.Warning, MessageBoxResult.Cancel) == MessageBoxResult.OK;

    /// <summary>
    /// Sends files or folders to the recycle bin without any dialog. Callers check afterwards which ones are gone, and
    /// call <see cref="AskIfNoRecycleBin"/> first for anything but empty folders, which hold nothing to lose.
    /// </summary>
    public static void RecycleSilently(IReadOnlyList<string> paths)
    {
        const FileOperationFlags flags =
            FileOperationFlags.AllowUndo | FileOperationFlags.NoConfirmation | FileOperationFlags.Silent | FileOperationFlags.NoErrorUI;
        Recycle(paths, IntPtr.Zero, flags);
        // Windows gives up at the first one in use, and leaves those after it: each one left gets its own try.
        if (paths.Count > 1)
            foreach (string path in paths.Where(p => System.IO.File.Exists(p) || System.IO.Directory.Exists(p)))
                Recycle([path], IntPtr.Zero, flags);
    }

    private static void Recycle(IReadOnlyList<string> paths, IntPtr owner, FileOperationFlags flags)
    {
        if (paths.Count == 0)
            return;
        // Several paths in one call: each ends with a NUL, the list with a second one.
        var operation = new SHFILEOPSTRUCT
        {
            hwnd = owner,
            wFunc = FO_DELETE,
            pFrom = string.Join('\0', paths) + "\0\0",
            fFlags = (ushort)flags,
        };
        // The shell file operations expect a single-threaded apartment.
        if (Thread.CurrentThread.GetApartmentState() == ApartmentState.STA)
            SHFileOperation(ref operation);
        else
            RunOnSta(() => SHFileOperation(ref operation));
    }

    private static void RunOnSta(Action action)
    {
        Exception? error = null;
        var thread = new Thread(() =>
        {
            try { action(); }
            catch (Exception ex) { error = ex; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (error is not null)
            throw error;
    }

    /// <summary>Unit names in the UI language, for <see cref="SizeFormat"/>.</summary>
    public static string[] SizeUnits => Strings.Get("SizeUnits").Split(',');

    public static string FormatSize(long bytes) => SizeFormat.Format(bytes, SizeUnits, CultureInfo.CurrentCulture);

    public static string FormatCount(long count) => count.ToString("N0", CultureInfo.CurrentCulture);

    /// <summary>"145 of 1,600 (9%)"; 100% only once everything is done.</summary>
    public static string FormatProgress(long done, long total) =>
        Strings.Format("ProgressCount", FormatCount(done), FormatCount(total), total > 0 ? done * 100 / total : 100);

    // ---------------------------------------------------------------- Win32

    private const uint FO_DELETE = 3;

    [Flags]
    private enum FileOperationFlags : ushort
    {
        Silent = 0x0004,
        NoConfirmation = 0x0010,
        AllowUndo = 0x0040,
        NoErrorUI = 0x0400,
        WantNukeWarning = 0x4000,
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct SHFILEOPSTRUCT
    {
        public IntPtr hwnd;
        public uint wFunc;
        public string pFrom;
        public string? pTo;
        public ushort fFlags;
        public int fAnyOperationsAborted;
        public IntPtr hNameMappings;
        public string? lpszProgressTitle;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHFileOperation(ref SHFILEOPSTRUCT fileOp);

    [StructLayout(LayoutKind.Sequential)]
    private struct SHQUERYRBINFO
    {
        public int cbSize;
        public long i64Size;
        public long i64NumItems;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHQueryRecycleBinW")]
    private static extern int SHQueryRecycleBin(string rootPath, ref SHQUERYRBINFO info);
}
