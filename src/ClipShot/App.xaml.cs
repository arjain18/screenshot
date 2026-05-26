using System.Drawing;
using System.Windows;
using System.Windows.Forms;
using ClipShot.Core.Services;
using ClipShot.Services;
using Application = System.Windows.Application;
using NotifyIcon = System.Windows.Forms.NotifyIcon;

namespace ClipShot;

public partial class App : Application
{
    private NotifyIcon? _trayIcon;
    private ApplicationController? _controller;
    private MainWindow? _mainWindow;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        ShutdownMode = ShutdownMode.OnExplicitShutdown;
        DispatcherUnhandledException += (_, args) =>
        {
            try
            {
                System.Windows.MessageBox.Show(
                    $"{args.Exception.GetType().Name}: {args.Exception.Message}",
                    "ClipShot",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch
            {
                // ignore secondary failures
            }
            args.Handled = true;
        };

        var settingsService = new SettingsService();
        var controller = new ApplicationController(
            settingsService,
            new ScreenCaptureService(),
            new ClipboardLogService(),
            new NotificationService());

        var hotkeys = new GlobalHotkeyService();
        _controller = controller;
        _mainWindow = new MainWindow(controller, hotkeys);
        MainWindow = _mainWindow;
        controller.AttachMainWindow(_mainWindow);

        SetupTray(controller, _mainWindow);
        _mainWindow.Show();
    }

    private void SetupTray(ApplicationController controller, MainWindow mainWindow)
    {
        _trayIcon = new NotifyIcon
        {
            Text = "ClipShot — screenshot or clipboard",
            Visible = true,
            Icon = SystemIcons.Application
        };

        var menu = new ContextMenuStrip();
        menu.Items.Add("Show toolbar", null, (_, _) => ShowToolbar(mainWindow));
        menu.Items.Add("Capture screen", null, (_, _) => controller.CaptureFullScreen());
        menu.Items.Add("Capture region", null, (_, _) => controller.StartRegionCapture());
        menu.Items.Add("Append clipboard to notes log", null, (_, _) => controller.SaveClipboardToNotes());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Settings", null, (_, _) => controller.ShowSettings());
        menu.Items.Add("Help", null, (_, _) => controller.ShowHelp());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, (_, _) => controller.Shutdown());

        _trayIcon.ContextMenuStrip = menu;
        _trayIcon.DoubleClick += (_, _) => ShowToolbar(mainWindow);
    }

    private static void ShowToolbar(Window window)
    {
        window.Show();
        window.Activate();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (_trayIcon is not null)
        {
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
        }
        base.OnExit(e);
    }
}
