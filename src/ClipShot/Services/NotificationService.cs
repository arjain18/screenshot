using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using ClipShot.Windows;

namespace ClipShot.Services;

public sealed class NotificationService
{
    public void ShowCaptureSuccess(string title, string filePath, bool enabled)
    {
        if (!enabled)
            return;

        ShowToast(title, Path.GetFileName(filePath), filePath, showOpenFile: true, thumbnailPath: filePath);
    }

    /// <summary>Multiple files saved; previews the first raster image path if possible.</summary>
    public void ShowCaptureBatchSaved(IReadOnlyList<string> paths, string outputFolder, bool enabled)
    {
        if (!enabled || paths.Count == 0)
            return;

        var title = "Screenshots saved";
        var body = $"{paths.Count} files saved:{Environment.NewLine}{outputFolder}";
        var thumb = paths.FirstOrDefault(IsRasterImagePath);
        var explorerTarget = PickExplorerTarget(outputFolder, paths);

        ShowToast(title, body, explorerTarget, showOpenFile: false, thumbnailPath: thumb);
    }

    public void ShowLogAppendSuccess(string notesLogPath, bool enabled)
    {
        if (!enabled)
            return;

        var body = $"Clipboard text was appended to:{Environment.NewLine}{notesLogPath}";
        ShowToast("Notes log saved", body, notesLogPath, showOpenFile: true, thumbnailPath: null);
    }

    /// <summary>Toast without thumbnail. Pass <paramref name="pathForExplorer"/> to show Open folder only.</summary>
    public void ShowMessage(string title, string message, bool enabled, string? pathForExplorer = null)
    {
        if (!enabled)
            return;

        ShowToast(title, message, pathForExplorer ?? string.Empty, showOpenFile: false, thumbnailPath: null);
    }

    private static void ShowToast(
        string title,
        string body,
        string pathForActions,
        bool showOpenFile,
        string? thumbnailPath)
    {
        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            try
            {
                var toast = new ToastPopupWindow(title, body, pathForActions, showOpenFile, thumbnailPath);
                toast.Show();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Toast: {ex.Message}");
            }
        });
    }

    /// <summary>Folder preferred; otherwise directory of first file.</summary>
    private static string PickExplorerTarget(string outputFolder, IReadOnlyList<string> paths)
    {
        if (Directory.Exists(outputFolder))
            return outputFolder;

        foreach (var p in paths)
        {
            var dir = Path.GetDirectoryName(p);
            if (!string.IsNullOrEmpty(dir))
                return dir;
        }

        return outputFolder;
    }

    private static readonly string[] RasterExtensions =
        [".png", ".jpg", ".jpeg", ".bmp", ".gif", ".tif", ".tiff", ".webp"];

    private static bool IsRasterImagePath(string path)
    {
        var e = Path.GetExtension(path);
        foreach (var s in RasterExtensions)
        {
            if (string.Equals(e, s, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    public static void OpenFile(string path)
    {
        if (File.Exists(path))
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
    }

    public static void OpenFolder(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return;

        if (Directory.Exists(path))
        {
            Process.Start(new ProcessStartInfo("explorer.exe", path) { UseShellExecute = true });
            return;
        }

        var folder = File.Exists(path) ? Path.GetDirectoryName(path) : null;
        if (!string.IsNullOrEmpty(folder) && Directory.Exists(folder))
            Process.Start(new ProcessStartInfo("explorer.exe", folder) { UseShellExecute = true });
    }
}
