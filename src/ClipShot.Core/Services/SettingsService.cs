using System.Text.Json;
using System.Text.Json.Serialization;
using ClipShot.Core.Models;

namespace ClipShot.Core.Services;

public sealed class SettingsService
{
    public const string AppFolderName = "ClipShot";
    public const string PublisherFolder = "CodeBhai";
    public const string PortableMarkerFile = "portable.marker";
    public const string SettingsFileName = "settings.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    private readonly string _settingsPath;
    private readonly bool _isPortable;

    public SettingsService()
    {
        var exeDir = AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var portableMarker = Path.Combine(exeDir, PortableMarkerFile);
        _isPortable = File.Exists(portableMarker);

        if (_isPortable)
            _settingsPath = Path.Combine(exeDir, SettingsFileName);
        else
        {
            var folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                PublisherFolder,
                AppFolderName);
            Directory.CreateDirectory(folder);
            _settingsPath = Path.Combine(folder, SettingsFileName);
        }
    }

    public bool IsPortable => _isPortable;

    public string SettingsPath => _settingsPath;

    public AppSettings Load()
    {
        if (!File.Exists(_settingsPath))
        {
            var defaults = AppSettings.CreateDefault();
            Save(defaults);
            return defaults;
        }

        try
        {
            var json = File.ReadAllText(_settingsPath);
            var settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
            if (settings is null)
                return AppSettings.CreateDefault();

            if (string.IsNullOrWhiteSpace(settings.OutputDirectory))
                settings.OutputDirectory = AppSettings.CreateDefault().OutputDirectory;
            if (string.IsNullOrWhiteSpace(settings.NotesLogPath))
                settings.NotesLogPath = AppSettings.CreateDefault().NotesLogPath;

            return settings;
        }
        catch
        {
            return AppSettings.CreateDefault();
        }
    }

    public void Save(AppSettings settings)
    {
        settings.Version = AppSettings.CurrentVersion;
        Directory.CreateDirectory(Path.GetDirectoryName(_settingsPath)!);
        var json = JsonSerializer.Serialize(settings, JsonOptions);
        File.WriteAllText(_settingsPath, json);
    }
}
