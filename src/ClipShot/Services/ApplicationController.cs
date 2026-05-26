using System.Windows;
using ClipShot.Core.Models;
using ClipShot.Core.Services;
using ClipShot.Windows;

namespace ClipShot.Services;

public sealed class ApplicationController
{
    private readonly SettingsService _settingsService;
    private readonly ScreenCaptureService _captureService;
    private readonly ClipboardLogService _clipboardService;
    private readonly NotificationService _notifications;

    private AppSettings _settings;
    private MainWindow? _mainWindow;
    private RegionSelectWindow? _regionWindow;

    public ApplicationController(
        SettingsService settingsService,
        ScreenCaptureService captureService,
        ClipboardLogService clipboardService,
        NotificationService notifications)
    {
        _settingsService = settingsService;
        _captureService = captureService;
        _clipboardService = clipboardService;
        _notifications = notifications;
        _settings = settingsService.Load();
    }

    public AppSettings Settings => _settings;

    public SettingsService SettingsService => _settingsService;

    public void AttachMainWindow(MainWindow window) => _mainWindow = window;

    public void ReloadSettings() => _settings = _settingsService.Load();

    public void SaveSettings() => _settingsService.Save(_settings);

    public void CaptureFullScreen()
    {
        RunCaptureAfterCountdown(() =>
        {
            try
            {
                var paths = _captureService.CaptureFullScreen(_settings);
                if (paths.Count == 0)
                {
                    FailInfo("Screenshot",
                        "Nothing was captured. Check monitors or choose a different capture mode in Settings.");
                    return;
                }
                NotifyCapture(paths);
            }
            catch (Exception ex)
            {
                FailCapture(ex);
            }
        });
    }

    public void CaptureActiveWindow()
    {
        RunCaptureAfterCountdown(() =>
        {
            try
            {
                var path = _captureService.TryCaptureActiveWindow(_settings);
                if (path is null)
                {
                    _notifications.ShowMessage("ClipShot", "Could not capture the active window.", _settings.ShowNotifications);
                    return;
                }
                NotifyCapture(new[] { path });
            }
            catch (Exception ex)
            {
                FailCapture(ex);
            }
        });
    }

    public void StartRegionCapture()
    {
        _regionWindow?.Close();
        _regionWindow = new RegionSelectWindow(rect =>
        {
            _regionWindow = null;
            RunCaptureAfterCountdown(() =>
            {
                try
                {
                    var path = _captureService.CaptureRegion(rect, _settings);
                    NotifyCapture(new[] { path });
                }
                catch (Exception ex)
                {
                    FailCapture(ex);
                }
            });
        });
        _regionWindow.Show();
    }

    public void SaveClipboardToNotes()
    {
        try
        {
            var path = _clipboardService.AppendClipboardText(_settings.NotesLogPath);
            _notifications.ShowLogAppendSuccess(path, _settings.ShowNotifications);
        }
        catch (Exception ex)
        {
            var hint =
                $"Screenshot folder:{Environment.NewLine}{_settings.OutputDirectory}{Environment.NewLine}{Environment.NewLine}Notes log:{Environment.NewLine}{_settings.NotesLogPath}";
            _notifications.ShowMessage("ClipShot", CaptureWriteErrorFormatter.FormatClipboard(ex, hint), true);
        }
    }

    public void ShowSettings()
    {
        var dialog = new SettingsWindow(_settings, _settingsService);
        if (dialog.ShowDialog() == true && dialog.ResultSettings is not null)
        {
            _settings = dialog.ResultSettings;
            SaveSettings();
            _mainWindow?.ApplySettings(_settings);
            _mainWindow?.RefreshHotkeys();
        }
    }

    public void ShowHelp()
    {
        var help = new HelpWindow(_settings);
        help.ShowDialog();
    }

    public void Shutdown()
    {
        SaveToolbarPosition();
        SaveSettings();
        System.Windows.Application.Current.Shutdown();
    }

    public void SaveToolbarPosition()
    {
        if (_mainWindow is null)
            return;
        _settings.Ui.ToolbarLeft = _mainWindow.Left;
        _settings.Ui.ToolbarTop = _mainWindow.Top;
    }

    private void RunCaptureAfterCountdown(Action captureAction)
    {
        var seconds = _settings.CaptureCountdownSeconds;
        if (seconds <= 0)
        {
            captureAction();
            return;
        }

        _mainWindow?.Hide();
        var countdown = new CountdownWindow(seconds, () =>
        {
            _mainWindow?.Show();
            captureAction();
        });
        countdown.ShowDialog();
    }

    private void FailInfo(string title, string message) =>
        _notifications.ShowMessage(title, message, enabled: true);

    private void FailCapture(Exception ex)
    {
        var message = CaptureWriteErrorFormatter.FormatScreenshot(ex, _settings.OutputDirectory);
        _notifications.ShowMessage("ClipShot", message, enabled: true);
    }

    private void NotifyCapture(IReadOnlyList<string> paths)
    {
        if (paths.Count == 0)
            return;

        if (paths.Count == 1)
            _notifications.ShowCaptureSuccess("Screenshot saved", paths[0], _settings.ShowNotifications);
        else
            _notifications.ShowCaptureBatchSaved(paths, _settings.OutputDirectory, _settings.ShowNotifications);
    }
}
