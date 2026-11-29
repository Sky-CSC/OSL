namespace OSL_UI.Images;

/// <summary>
/// Image formats the application accepts.
/// </summary>
public static class ImageFormats
{
    /// <summary>All the formats, with the dot, in lower case.</summary>
    public static readonly IReadOnlyList<string> All = [".png", ".jpg", ".jpeg", ".webp", ".gif", ".svg"];

    /// <summary>Photos and bitmaps only (no vector image): for the places where the image is used in CSS.</summary>
    public static readonly IReadOnlyList<string> Raster = [".png", ".jpg", ".jpeg", ".webp"];

    /// <summary>
    /// True when the extension of the path is one of <see cref="All"/>.
    /// </summary>
    /// <param name="path">File name or path</param>
    public static bool IsImage(string path) => All.Contains(Path.GetExtension(path).ToLowerInvariant());
}
