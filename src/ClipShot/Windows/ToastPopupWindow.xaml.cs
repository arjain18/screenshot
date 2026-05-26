using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using ClipShot.Services;

namespace ClipShot.Windows;

public partial class ToastPopupWindow : Window
{
    private readonly string _pathForActions;
    private readonly bool _isFile;

    /// <summary>
    /// Shows a toast. If thumbnailPath exists and looks like an image, a small preview is shown next to the text.
    /// </summary>
    public ToastPopupWindow(string title, string body, string pathForActions, bool isFileActions, string? thumbnailPath)
    {
        InitializeComponent();
        _pathForActions = pathForActions;
        _isFile = isFileActions;

        TitleText.Text = title;
        BodyText.Text = body;

        var allowActions = !string.IsNullOrWhiteSpace(pathForActions);
        ActionRow.Visibility = allowActions ? Visibility.Visible : Visibility.Collapsed;
        OpenFileButton.Visibility = isFileActions && allowActions ? Visibility.Visible : Visibility.Collapsed;

        ApplyThumbnail(thumbnailPath);

        var ttl = PreviewHost.Visibility == Visibility.Visible ? 9 : 6;
        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(ttl) };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            Close();
        };

        Loaded += (_, _) =>
        {
            PositionBottomRight();
            timer.Start();
        };
    }

    private void ApplyThumbnail(string? thumbnailPath)
    {
        PreviewHost.Visibility = Visibility.Collapsed;
        if (string.IsNullOrWhiteSpace(thumbnailPath))
            return;
        try
        {
            if (!File.Exists(thumbnailPath) || !IsRasterImage(thumbnailPath))
                return;

            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.UriSource = new Uri(Path.GetFullPath(thumbnailPath), UriKind.Absolute);
            bmp.DecodePixelWidth = 360;
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
            bmp.EndInit();
            bmp.Freeze();

            PreviewImage.Source = bmp;
            PreviewHost.Visibility = Visibility.Visible;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"ClipShot toast thumbnail: {ex.Message}");
            PreviewHost.Visibility = Visibility.Collapsed;
        }
    }

    private static readonly string[] RasterExtensions =
    [
        ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".tif", ".tiff", ".webp",
    ];

    private static bool IsRasterImage(string filePath)
    {
        var ext = Path.GetExtension(filePath);
        foreach (var s in RasterExtensions)
        {
            if (string.Equals(ext, s, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    private void PositionBottomRight()
    {
        var wa = SystemParameters.WorkArea;
        UpdateLayout();
        Left = wa.Right - ActualWidth - 16;
        Top = wa.Bottom - ActualHeight - 16;
        if (Top < wa.Top + 8)
            Top = wa.Top + 8;
        if (Left < wa.Left + 8)
            Left = wa.Left + 8;
    }

    private void OpenFile_Click(object sender, RoutedEventArgs e) => NotificationService.OpenFile(_pathForActions);

    private void OpenFolder_Click(object sender, RoutedEventArgs e) => NotificationService.OpenFolder(_pathForActions);
}
