namespace ClipShot.Core.Helpers;

public static class FileNameHelper
{
    public static string BuildTimestamp(string pattern)
    {
        var now = DateTime.Now;
        var result = pattern
            .Replace("{yyyy}", now.ToString("yyyy"), StringComparison.Ordinal)
            .Replace("{MM}", now.ToString("MM"), StringComparison.Ordinal)
            .Replace("{dd}", now.ToString("dd"), StringComparison.Ordinal)
            .Replace("{HH}", now.ToString("HH"), StringComparison.Ordinal)
            .Replace("{mm}", now.ToString("mm"), StringComparison.Ordinal)
            .Replace("{ss}", now.ToString("ss"), StringComparison.Ordinal)
            .Replace("{yyyy-MM-dd_HH-mm-ss}", now.ToString("yyyy-MM-dd_HH-mm-ss"), StringComparison.Ordinal);

        foreach (var c in Path.GetInvalidFileNameChars())
            result = result.Replace(c, '_');

        return result;
    }

    public static string GetExtension(Models.ImageFormatOption format) =>
        format == Models.ImageFormatOption.Jpeg ? ".jpg" : ".png";
}
