using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using ClipShot.Core.Models;
using ClipShot.Helpers;
using ClipShot.Services;

namespace ClipShot;

public partial class MainWindow : Window
{
    private readonly ApplicationController _controller;
    private readonly GlobalHotkeyService _hotkeys;

    public MainWindow(ApplicationController controller, GlobalHotkeyService hotkeys)
    {
        InitializeComponent();
        _controller = controller;
        _hotkeys = hotkeys;
        ApplySettings(_controller.Settings);
    }

    public void ApplySettings(AppSettings settings)
    {
        Left = settings.Ui.ToolbarLeft;
        Top = settings.Ui.ToolbarTop;
        Topmost = settings.Ui.AlwaysOnTop;

        var dark = settings.Ui.Theme.Equals("Dark", StringComparison.OrdinalIgnoreCase)
            || (settings.Ui.Theme.Equals("System", StringComparison.OrdinalIgnoreCase) && IsSystemDark());
        AcrylicHelper.Apply(this, settings.Ui.AcrylicOpacity, dark);
    }

    public void RefreshHotkeys()
    {
        var handle = new WindowInteropHelper(this).Handle;
        if (handle != IntPtr.Zero)
            RegisterHotkeys(handle);
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var handle = new WindowInteropHelper(this).Handle;
        _hotkeys.AttachMessageHook(this);
        RegisterHotkeys(handle);
    }

    private void RegisterHotkeys(IntPtr handle)
    {
        _hotkeys.UnregisterAll(handle);
        var s = _controller.Settings.Hotkeys;
        _hotkeys.Register(handle, "capture", s.CaptureScreen, () => Dispatcher.Invoke(_controller.CaptureFullScreen));
        _hotkeys.Register(handle, "region", s.CaptureRegion, () => Dispatcher.Invoke(_controller.StartRegionCapture));
        _hotkeys.Register(handle, "notes", s.SaveClipboardNotes, () => Dispatcher.Invoke(_controller.SaveClipboardToNotes));
        _hotkeys.Register(handle, "help", s.ShowHelp, () => Dispatcher.Invoke(_controller.ShowHelp));
        _hotkeys.Register(handle, "close", s.CloseApp, () => Dispatcher.Invoke(_controller.Shutdown));
    }

    private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 1)
            DragMove();
    }

    private void NotesButton_Click(object sender, RoutedEventArgs e) => _controller.SaveClipboardToNotes();

    private void CapturePrimaryButton_Click(object sender, RoutedEventArgs e)
    {
        CaptureModeFlyout.IsOpen = false;
        _controller.CaptureFullScreen();
    }

    private void CaptureFlyoutToggleButton_Click(object sender, RoutedEventArgs e) =>
        CaptureModeFlyout.IsOpen = !CaptureModeFlyout.IsOpen;

    private void CaptureFlyoutItem_Click(object sender, RoutedEventArgs e)
    {
        CaptureModeFlyout.IsOpen = false;
        if (sender is not FrameworkElement el || el.Tag is not string tag)
            return;

        switch (tag)
        {
            case "fullscreen":
                _controller.CaptureFullScreen();
                break;
            case "combined":
                RunWithTemporaryMultiMonitorMode(MultiMonitorMode.AllMonitorsCombined, _controller.CaptureFullScreen);
                break;
            case "region":
                _controller.StartRegionCapture();
                break;
            case "window":
                _controller.CaptureActiveWindow();
                break;
        }
    }

    private void RunWithTemporaryMultiMonitorMode(MultiMonitorMode mode, Action action)
    {
        var previous = _controller.Settings.MultiMonitorMode;
        _controller.Settings.MultiMonitorMode = mode;
        try
        {
            action();
        }
        finally
        {
            _controller.Settings.MultiMonitorMode = previous;
        }
    }

    private void SettingsButton_Click(object sender, RoutedEventArgs e) => _controller.ShowSettings();

    private void HelpButton_Click(object sender, RoutedEventArgs e) => _controller.ShowHelp();

    private void CloseButton_Click(object sender, RoutedEventArgs e) => _controller.Shutdown();

    private static bool IsSystemDark()
    {
        try
        {
            using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            var value = key?.GetValue("AppsUseLightTheme");
            return value is int i && i == 0;
        }
        catch
        {
            return true;
        }
    }
}
