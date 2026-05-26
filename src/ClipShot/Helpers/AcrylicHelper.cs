using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace ClipShot.Helpers;

public static class AcrylicHelper
{
    private const int DwmwaUseImmersiveDarkMode = 20;
    private const int DwmwaSystemBackdropType = 38;
    private const int DwmwaMicaEffect = 1029;

    public static void Apply(Window window, double opacity, bool darkMode)
    {
        window.AllowsTransparency = true;
        window.WindowStyle = WindowStyle.None;
        window.Background = System.Windows.Media.Brushes.Transparent;
        window.Opacity = opacity;

        window.SourceInitialized += (_, _) =>
        {
            var handle = new WindowInteropHelper(window).Handle;
            if (handle == IntPtr.Zero)
                return;

            TrySetBackdrop(handle);
            DwmSetWindowAttribute(handle, DwmwaUseImmersiveDarkMode, darkMode ? 1 : 0);
        };
    }

    private static void TrySetBackdrop(IntPtr handle)
    {
        // Prefer transient Acrylic for small floating toolbars (Windows 11).
        const int transientAcrylic = 3;
        const int mainMica = 2;
        if (DwmSetWindowAttribute(handle, DwmwaSystemBackdropType, transientAcrylic) != 0 &&
            DwmSetWindowAttribute(handle, DwmwaSystemBackdropType, mainMica) != 0)
        {
            DwmSetWindowAttribute(handle, DwmwaMicaEffect, 1);
        }
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, int attrValue);
}
