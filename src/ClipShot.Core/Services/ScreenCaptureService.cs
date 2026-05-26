using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ClipShot.Core.Helpers;
using ClipShot.Core.Models;

namespace ClipShot.Core.Services;

public sealed class ScreenCaptureService
{
    public IReadOnlyList<string> CaptureFullScreen(AppSettings settings)
    {
        EnsureOutputDirectory(settings.OutputDirectory);
        var baseName = FileNameHelper.BuildTimestamp(settings.FilenamePattern);
        var ext = FileNameHelper.GetExtension(settings.ImageFormat);

        return settings.MultiMonitorMode switch
        {
            MultiMonitorMode.AllMonitorsCombined => new[] { CaptureBounds(VirtualScreenBounds(), settings, baseName + ext) },
            MultiMonitorMode.PrimaryMonitorOnly => Screen.PrimaryScreen is { } primary
                ? new[] { CaptureScreen(primary, settings, baseName + ext) }
                : Array.Empty<string>(),
            MultiMonitorMode.ActiveMonitorOnly => new[] { CaptureScreen(Screen.FromHandle(GetForegroundWindow()), settings, baseName + ext) },
            _ => CaptureAllScreensSeparate(settings, baseName, ext)
        };
    }

    public string CaptureRegion(Rectangle bounds, AppSettings settings)
    {
        EnsureOutputDirectory(settings.OutputDirectory);
        var baseName = FileNameHelper.BuildTimestamp(settings.FilenamePattern);
        var ext = FileNameHelper.GetExtension(settings.ImageFormat);
        var path = Path.Combine(settings.OutputDirectory, baseName + "_region" + ext);
        using var bitmap = CaptureRectangle(bounds);
        SaveBitmap(bitmap, path, settings.ImageFormat, settings.JpegQuality);
        return path;
    }

    public string? TryCaptureActiveWindow(AppSettings settings)
    {
        var handle = GetForegroundWindow();
        if (handle == IntPtr.Zero)
            return null;

        if (!GetWindowRect(handle, out var rect))
            return null;

        var bounds = new Rectangle(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);
        if (bounds.Width <= 0 || bounds.Height <= 0)
            return null;

        EnsureOutputDirectory(settings.OutputDirectory);
        var baseName = FileNameHelper.BuildTimestamp(settings.FilenamePattern);
        var ext = FileNameHelper.GetExtension(settings.ImageFormat);
        var path = Path.Combine(settings.OutputDirectory, baseName + "_window" + ext);
        using var bitmap = CaptureRectangle(bounds);
        SaveBitmap(bitmap, path, settings.ImageFormat, settings.JpegQuality);
        return path;
    }

    private IReadOnlyList<string> CaptureAllScreensSeparate(AppSettings settings, string baseName, string ext)
    {
        var paths = new List<string>();
        var screens = Screen.AllScreens;
        for (var i = 0; i < screens.Length; i++)
        {
            var suffix = screens.Length > 1 ? $"_Display{i + 1}" : string.Empty;
            paths.Add(CaptureScreen(screens[i], settings, baseName + suffix + ext));
        }
        return paths;
    }

    private static string CaptureScreen(Screen screen, AppSettings settings, string fileName)
    {
        var path = Path.Combine(settings.OutputDirectory, fileName);
        using var bitmap = CaptureRectangle(screen.Bounds);
        SaveBitmap(bitmap, path, settings.ImageFormat, settings.JpegQuality);
        return path;
    }

    private static string CaptureBounds(Rectangle bounds, AppSettings settings, string fileName)
    {
        var path = Path.Combine(settings.OutputDirectory, fileName);
        using var bitmap = CaptureRectangle(bounds);
        SaveBitmap(bitmap, path, settings.ImageFormat, settings.JpegQuality);
        return path;
    }

    public static Bitmap CaptureRectangle(Rectangle bounds)
    {
        var bitmap = new Bitmap(bounds.Width, bounds.Height);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size, CopyPixelOperation.SourceCopy);
        return bitmap;
    }

    public static void SaveBitmap(Image image, string path, ImageFormatOption format, int jpegQuality)
    {
        if (format == ImageFormatOption.Jpeg)
        {
            var codec = ImageCodecInfo.GetImageEncoders().FirstOrDefault(c => c.FormatID == ImageFormat.Jpeg.Guid);
            if (codec is not null)
            {
                using var encoderParams = new EncoderParameters(1);
                encoderParams.Param[0] = new EncoderParameter(Encoder.Quality, Math.Clamp(jpegQuality, 1, 100));
                image.Save(path, codec, encoderParams);
                return;
            }
        }

        image.Save(path, ImageFormat.Png);
    }

    private static void EnsureOutputDirectory(string path) => Directory.CreateDirectory(path);

    private static Rectangle VirtualScreenBounds()
    {
        var left = SystemInformation.VirtualScreen.Left;
        var top = SystemInformation.VirtualScreen.Top;
        var width = SystemInformation.VirtualScreen.Width;
        var height = SystemInformation.VirtualScreen.Height;
        return new Rectangle(left, top, width, height);
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr hWnd, out Rect rect);

    [StructLayout(LayoutKind.Sequential)]
    private struct Rect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }
}
