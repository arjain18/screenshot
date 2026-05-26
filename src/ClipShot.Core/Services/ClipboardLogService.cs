namespace ClipShot.Core.Services;

public sealed class ClipboardLogService
{
    public string AppendClipboardText(string logPath)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);
        if (!File.Exists(logPath))
            File.WriteAllText(logPath, string.Empty);

        var text = System.Windows.Forms.Clipboard.ContainsText()
            ? System.Windows.Forms.Clipboard.GetText()
            : string.Empty;

        var timestamp = DateTime.Now.ToString("G");
        var block =
            "========================================" + Environment.NewLine +
            timestamp + Environment.NewLine +
            "========================================" + Environment.NewLine +
            text + Environment.NewLine + Environment.NewLine;

        File.AppendAllText(logPath, block);
        return logPath;
    }
}
