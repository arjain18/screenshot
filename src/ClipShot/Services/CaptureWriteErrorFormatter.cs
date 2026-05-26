using System.IO;
using System.Runtime.InteropServices;

namespace ClipShot.Services;

/// <summary>
/// Maps technical exceptions to short, actionable text (no raw GDI+ jargon).
/// </summary>
internal static class CaptureWriteErrorFormatter
{
    internal static string FormatScreenshot(Exception ex, string screenshotsFolderDisplay) =>
        FormatCore(ex, topic: "Screenshot", configuredPathDisplay: screenshotsFolderDisplay);

    internal static string FormatClipboard(Exception ex, string pathContextLines) =>
        FormatCore(ex, topic: "Clipboard save", configuredPathDisplay: pathContextLines);

    private static string FormatCore(Exception ex, string topic, string? configuredPathDisplay)
    {
        if (LooksLikeInsufficientMemory(ex))
        {
            return "The capture was too large to save (out of memory). Try a smaller region or fewer monitors, then try again.";
        }

        if (LooksLikeDeniedOrBlockedFolder(ex) || LooksLikeGdiPlusSaveIssue(ex))
        {
            var folderHint = string.IsNullOrWhiteSpace(configuredPathDisplay)
                ? "(set in ClipShot Settings)"
                : configuredPathDisplay;

            return $"{topic}: couldn\u2019t finish saving the file.{Environment.NewLine}{Environment.NewLine}" +
                $"What to try:{Environment.NewLine}" +
                $"\u2022 Open ClipShot Settings and pick a folder you can save to \u2014 for example create C:\\ClipShot and choose that path.{Environment.NewLine}" +
                $"\u2022 If Controlled folder access is on: Windows Security \u2192 Ransomware protection \u2192 allow ClipShot, or save outside protected folders.{Environment.NewLine}" +
                $"{Environment.NewLine}Configured paths:{Environment.NewLine}{folderHint}";
        }

        var compact = SanitizeTechnical(CompactExceptionMessage(ex));
        var headline = $"{topic} didn\u2019t succeed.";
        return string.IsNullOrWhiteSpace(compact) ? headline : $"{headline}{Environment.NewLine}{compact}";
    }

    private static bool LooksLikeInsufficientMemory(Exception ex) =>
        ex is OutOfMemoryException || ex.InnerException is OutOfMemoryException;

    private static bool LooksLikeDeniedOrBlockedFolder(Exception ex)
    {
        for (var e = ex; e is not null; e = e.InnerException)
        {
            if (e is UnauthorizedAccessException)
                return true;
            if (e is IOException io)
            {
                if (unchecked((uint)io.HResult) == 0x80070005U)
                    return true;
                if (ContainsAccessDeniedCue(io.Message))
                    return true;
            }
            if (ContainsAccessDeniedCue(e.Message))
                return true;
        }
        return false;
    }

    private static bool ContainsAccessDeniedCue(string message)
    {
        if (string.IsNullOrEmpty(message))
            return false;
        return message.IndexOf("denied", StringComparison.OrdinalIgnoreCase) >= 0
               || message.IndexOf("Access to the path", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static bool LooksLikeGdiPlusSaveIssue(Exception ex)
    {
        for (var e = ex; e is not null; e = e.InnerException)
        {
            if (e is ExternalException xe)
            {
                if (ContainsGdiCue(xe.Message))
                    return true;
                if (xe.Message.IndexOf("generic error", StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }
            if (ContainsGdiCue(e.Message))
                return true;
        }
        return false;
    }

    private static bool ContainsGdiCue(string message)
    {
        if (string.IsNullOrEmpty(message))
            return false;
        return message.IndexOf("GDI+", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static string SanitizeTechnical(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
            return string.Empty;
        if (ContainsGdiCue(message)
            || message.IndexOf("generic error", StringComparison.OrdinalIgnoreCase) >= 0)
            return string.Empty;
        return message;
    }

    private static string CompactExceptionMessage(Exception ex)
    {
        var msg = string.IsNullOrWhiteSpace(ex.Message) ? string.Empty : ex.Message.Trim();
        if (string.IsNullOrEmpty(msg)
            || msg.StartsWith("Exception of type", StringComparison.OrdinalIgnoreCase))
            return "If this keeps happening, change paths in Settings or restart ClipShot.";
        if (msg.Length > 280)
            return msg[..277] + "\u2026";
        return msg;
    }
}
