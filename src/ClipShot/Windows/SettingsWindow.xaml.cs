using System.IO;
using System.Windows;
using ClipShot.Core.Models;
using Microsoft.Win32;
using ClipShot.Core.Services;

namespace ClipShot.Windows;

public partial class SettingsWindow : Window
{
    private readonly AppSettings _working;
    private readonly SettingsService _settingsService;

    public AppSettings? ResultSettings { get; private set; }

    public SettingsWindow(AppSettings settings, SettingsService settingsService)
    {
        InitializeComponent();
        _settingsService = settingsService;
        _working = Clone(settings);

        OutputDirectoryBox.Text = _working.OutputDirectory;
        NotesLogPathBox.Text = _working.NotesLogPath;
        CountdownBox.Text = _working.CaptureCountdownSeconds.ToString();
        NotificationsCheck.IsChecked = _working.ShowNotifications;
        AlwaysOnTopCheck.IsChecked = _working.Ui.AlwaysOnTop;

        MonitorModeBox.ItemsSource = Enum.GetValues<MultiMonitorMode>();
        MonitorModeBox.SelectedItem = _working.MultiMonitorMode;
        ImageFormatBox.ItemsSource = Enum.GetValues<ImageFormatOption>();
        ImageFormatBox.SelectedItem = _working.ImageFormat;

        HotkeyCaptureBox.Text = _working.Hotkeys.CaptureScreen;
        HotkeyRegionBox.Text = _working.Hotkeys.CaptureRegion;
        HotkeyNotesBox.Text = _working.Hotkeys.SaveClipboardNotes;
        HotkeyHelpBox.Text = _working.Hotkeys.ShowHelp;
        HotkeyCloseBox.Text = _working.Hotkeys.CloseApp;

        SettingsPathLabel.Text = $"Settings file: {_settingsService.SettingsPath}" +
            (_settingsService.IsPortable ? " (portable)" : string.Empty);
    }

    private void BrowseOutput_Click(object sender, RoutedEventArgs e)
    {
        var path = BrowseFolder(OutputDirectoryBox.Text);
        if (path is not null)
            OutputDirectoryBox.Text = path;
    }

    private void BrowseNotes_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = "Log files|*.log|All files|*.*",
            FileName = Path.GetFileName(NotesLogPathBox.Text),
            InitialDirectory = Path.GetDirectoryName(NotesLogPathBox.Text) ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };
        if (dialog.ShowDialog() == true)
            NotesLogPathBox.Text = dialog.FileName;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        _working.OutputDirectory = OutputDirectoryBox.Text.Trim();
        _working.NotesLogPath = NotesLogPathBox.Text.Trim();
        _working.MultiMonitorMode = (MultiMonitorMode)(MonitorModeBox.SelectedItem ?? MultiMonitorMode.EachMonitorSeparate);
        _working.ImageFormat = (ImageFormatOption)(ImageFormatBox.SelectedItem ?? ImageFormatOption.Png);
        _working.ShowNotifications = NotificationsCheck.IsChecked == true;
        _working.Ui.AlwaysOnTop = AlwaysOnTopCheck.IsChecked == true;

        if (int.TryParse(CountdownBox.Text, out var countdown) && countdown >= 0 && countdown <= 30)
            _working.CaptureCountdownSeconds = countdown;

        _working.Hotkeys.CaptureScreen = HotkeyCaptureBox.Text.Trim();
        _working.Hotkeys.CaptureRegion = HotkeyRegionBox.Text.Trim();
        _working.Hotkeys.SaveClipboardNotes = HotkeyNotesBox.Text.Trim();
        _working.Hotkeys.ShowHelp = HotkeyHelpBox.Text.Trim();
        _working.Hotkeys.CloseApp = HotkeyCloseBox.Text.Trim();

        ResultSettings = _working;
        DialogResult = true;
        Close();
    }

    private static string? BrowseFolder(string initial)
    {
        var dialog = new OpenFolderDialog
        {
            InitialDirectory = Directory.Exists(initial) ? initial : Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
        };
        return dialog.ShowDialog() == true ? dialog.FolderName : null;
    }

    private static AppSettings Clone(AppSettings source) =>
        System.Text.Json.JsonSerializer.Deserialize<AppSettings>(
            System.Text.Json.JsonSerializer.Serialize(source)) ?? AppSettings.CreateDefault();
}
