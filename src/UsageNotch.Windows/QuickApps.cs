using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media.Imaging;
using UsageNotch.Core;

namespace UsageNotch.Windows;

public interface IQuickApps
{
    IReadOnlyList<QuickApp> Installed();
    BitmapSource? Icon(QuickApp app);
    bool Launch(QuickApp app);
}

public sealed class QuickApps : IQuickApps
{
    private const string AppsFolder = "shell:AppsFolder";

    public IReadOnlyList<QuickApp> Installed() => WithFolder(folder =>
    {
        var apps = new List<QuickApp>();
        foreach (var item in folder.Items())
        {
            string name = item.Name;
            string target = item.Path;
            if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(target))
                apps.Add(new(name, AppTargetKind.Installed, target));
        }
        return apps.DistinctBy(a => a.Target, StringComparer.OrdinalIgnoreCase)
            .OrderBy(a => a.Name, StringComparer.CurrentCultureIgnoreCase).ToArray();
    });

    public bool Launch(QuickApp app)
    {
        if (app.Kind == AppTargetKind.Installed)
        {
            return WithFolder(folder =>
            {
                foreach (var item in folder.Items())
                {
                    if (!string.Equals((string)item.Path, app.Target, StringComparison.OrdinalIgnoreCase)) continue;
                    item.InvokeVerb();
                    return true;
                }
                return false;
            });
        }
        if (!Path.IsPathFullyQualified(app.Target) || !File.Exists(app.Target) ||
            Path.GetExtension(app.Target).ToLowerInvariant() is not (".exe" or ".lnk")) return false;
        using var process = Process.Start(new ProcessStartInfo(app.Target) { UseShellExecute = true });
        return true;
    }

    public BitmapSource? Icon(QuickApp app)
    {
        IntPtr item = IntPtr.Zero;
        FileInfo info = default;
        try
        {
            if (app.Kind == AppTargetKind.Installed)
            {
                if (SHParseDisplayName(AppsFolder + "\\" + app.Target, IntPtr.Zero, out item, 0, out _) < 0) return null;
                SHGetFileInfo(item, 0, out info, (uint)Marshal.SizeOf<FileInfo>(), 0x108);
            }
            else SHGetFileInfo(app.Target, 0, out info, (uint)Marshal.SizeOf<FileInfo>(), 0x100);
            if (info.Icon == IntPtr.Zero) return null;
            var source = Imaging.CreateBitmapSourceFromHIcon(info.Icon, Int32Rect.Empty, BitmapSizeOptions.FromWidthAndHeight(32, 32));
            source.Freeze();
            return source;
        }
        finally
        {
            if (info.Icon != IntPtr.Zero) DestroyIcon(info.Icon);
            if (item != IntPtr.Zero) Marshal.FreeCoTaskMem(item);
        }
    }

    private static T WithFolder<T>(Func<dynamic, T> run)
    {
        var type = Type.GetTypeFromProgID("Shell.Application") ?? throw new InvalidOperationException("Windows app picker is unavailable.");
        dynamic shell = Activator.CreateInstance(type)!;
        dynamic? folder = null;
        try
        {
            folder = shell.NameSpace(AppsFolder);
            if (folder is null) throw new InvalidOperationException("Windows app picker is unavailable.");
            return run(folder);
        }
        finally
        {
            if (folder is not null) Marshal.ReleaseComObject(folder);
            Marshal.ReleaseComObject(shell);
        }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct FileInfo
    {
        public IntPtr Icon;
        public int IconIndex;
        public uint Attributes;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string DisplayName;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)] public string TypeName;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHParseDisplayName(string name, IntPtr bindContext, out IntPtr item, uint mask, out uint attrs);
    [DllImport("shell32.dll", EntryPoint = "SHGetFileInfoW", CharSet = CharSet.Unicode)]
    private static extern IntPtr SHGetFileInfo(string path, uint attrs, out FileInfo info, uint size, uint flags);
    [DllImport("shell32.dll", EntryPoint = "SHGetFileInfoW")]
    private static extern IntPtr SHGetFileInfo(IntPtr item, uint attrs, out FileInfo info, uint size, uint flags);
    [DllImport("user32.dll")]
    private static extern bool DestroyIcon(IntPtr icon);
}
