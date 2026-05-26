namespace ClipShot.Core.Models;

public sealed class AppSettings
{
    public const int CurrentVersion = 1;

    public int Version { get; set; } = CurrentVersion;

    public string OutputDirectory { get; set; } = "";

    public string NotesLogPath { get; set; } = "";

    public ImageFormatOption ImageFormat { get; set; } = ImageFormatOption.Png;

    public int JpegQuality { get; set; } = 90;

    public MultiMonitorMode MultiMonitorMode { get; set; } = MultiMonitorMode.EachMonitorSeparate;

    public string FilenamePattern { get; set; } = "{yyyy-MM-dd_HH-mm-ss}";

    public HotkeySettings Hotkeys { get; set; } = new();

    public UiSettings Ui { get; set; } = new();

    public bool ShowNotifications { get; set; } = true;

    public int CaptureCountdownSeconds { get; set; }

    public static AppSettings CreateDefault()
    {
        var pictures = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
        var documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        return new AppSettings
        {
            OutputDirectory = Path.Combine(pictures, "ClipShot"),
            NotesLogPath = Path.Combine(documents, "ClipShot", "notes.log"),
            Hotkeys = HotkeySettings.CreateDefaults(),
            Ui = UiSettings.CreateDefaults()
        };
    }
}

public sealed class HotkeySettings
{
    public string CaptureScreen { get; set; } = "Alt+S";
    public string CaptureRegion { get; set; } = "Alt+R";
    public string SaveClipboardNotes { get; set; } = "Alt+N";
    public string ShowHelp { get; set; } = "Alt+H";
    public string CloseApp { get; set; } = "Alt+Q";

    public static HotkeySettings CreateDefaults() => new();
}

public sealed class UiSettings
{
    public string Theme { get; set; } = "System";
    public double AcrylicOpacity { get; set; } = 0.88;
    public bool AlwaysOnTop { get; set; } = true;
    public double ToolbarLeft { get; set; } = 80;
    public double ToolbarTop { get; set; } = 40;

    public static UiSettings CreateDefaults() => new();
}
