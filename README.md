# ClipShot

**Screenshots & clipboard for Windows** — by [CodeBhai.com](https://codebhai.com)

ClipShot is an open-source replacement for Snap-PE, built for **Windows 10 and 11**. It provides a compact floating toolbar, system tray, multi-monitor capture, clipboard logging, global hotkeys, and toast notifications.

## Features

- Floating semi-transparent toolbar (always on top)
- **Screenshot**: full screen, all monitors (separate or combined), region, active window
- **Notes log**: append **clipboard text** to a log file (first toolbar icon / tray); toast offers **Open file** and **Open folder** for that log
- Configurable output folder and notes path
- Global hotkeys (customizable in Settings)
- Toast notifications with **Open file** / **Open folder**
- Optional capture countdown
- Portable mode: place `portable.marker` next to `ClipShot.exe`

## Settings location

| Mode | Path |
|------|------|
| Default | `%LocalAppData%\CodeBhai\ClipShot\settings.json` |
| Portable | `settings.json` next to the executable (when `portable.marker` exists) |

Default screenshot folder: `%UserProfile%\Pictures\ClipShot`  
Default notes log: `%UserProfile%\Documents\ClipShot\notes.log`

## Build

```bash
cd c:\Repo\screenshot
dotnet build
dotnet run --project src\ClipShot\ClipShot.csproj
```

### Single-file publish

```bash
dotnet publish src\ClipShot\ClipShot.csproj -c Release -r win-x64 --self-contained true ^
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

Output: `src\ClipShot\bin\Release\net8.0-windows\win-x64\publish\ClipShot.exe`

## Default hotkeys

| Hotkey | Action |
|--------|--------|
| Alt+S | Capture screen |
| Alt+R | Capture region |
| Alt+N | Append clipboard text to notes log |
| Alt+H | Help |
| Alt+Q | Exit |

## License

MIT — see [LICENSE](LICENSE).
