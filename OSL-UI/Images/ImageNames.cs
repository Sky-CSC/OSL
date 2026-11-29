using System.Text;

namespace OSL_UI.Images;

/// <summary>
/// Turns what a user types (name of a team, name of a file) into a name that can be used for a folder or a file
/// in the web folder: nothing that leaves the folder, nothing that breaks a URL, nothing a system refuses.
/// </summary>
public static class ImageNames
{
    private const int MaxLength = 60;

    /// <summary>Characters replaced by "_": forbidden by the file systems, or with a meaning in a URL ("#" and "%").</summary>
    private static readonly HashSet<char> Forbidden = [.. Path.GetInvalidFileNameChars(), '\\', '/', ':', '*', '?', '"', '<', '>', '|', '#', '%'];

    /// <summary>Names Windows does not allow for a file or a folder.</summary>
    private static readonly HashSet<string> Reserved = new(StringComparer.OrdinalIgnoreCase)
    {
        "CON", "PRN", "AUX", "NUL",
        "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
        "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"
    };

    /// <summary>
    /// Name of a folder (the spaces are kept: "Lord Of The Ring" stays "Lord Of The Ring").
    /// </summary>
    /// <param name="name">Name typed by the user</param>
    /// <param name="fallback">Name used when nothing usable is left</param>
    public static string Folder(string? name, string fallback = "default") => Clean(name, keepSpaces: true, fallback);

    /// <summary>
    /// Name of a file, without its extension (the spaces become "-").
    /// </summary>
    /// <param name="name">Name typed by the user</param>
    /// <param name="fallback">Name used when nothing usable is left</param>
    public static string FileBase(string? name, string fallback = "image") => Clean(name, keepSpaces: false, fallback);

    private static string Clean(string? name, bool keepSpaces, string fallback)
    {
        if (string.IsNullOrWhiteSpace(name))
            return fallback;

        var builder = new StringBuilder(name.Length);
        foreach (char c in name.Trim())
        {
            if (char.IsControl(c) || Forbidden.Contains(c))
                builder.Append('_');
            else if (char.IsWhiteSpace(c))
                builder.Append(keepSpaces ? ' ' : '-');
            else
                builder.Append(c);
        }

        // No hidden file, no "..", no dot or space at the end (Windows removes them)
        string cleaned = builder.ToString().Trim('.', ' ');
        if (cleaned.Length > MaxLength)
            cleaned = cleaned[..MaxLength].TrimEnd('.', ' ');

        if (cleaned.Length == 0)
            return fallback;

        return Reserved.Contains(cleaned) ? "_" + cleaned : cleaned;
    }
}
