using Microsoft.AspNetCore.Components.Forms;

namespace OSL_UI.Images;

/// <summary>
/// Result of the import of an image.
/// </summary>
/// <param name="Path">Path of the image in the web folder (for example <c>temp/3fa9...png</c>), null when it failed</param>
/// <param name="Error">What to tell the user when it failed, null otherwise</param>
public sealed record ImageUploadResult(string? Path, string? Error)
{
    /// <summary>True when the image was saved.</summary>
    public bool Success => Error is null && Path is not null;

    /// <summary>The import failed.</summary>
    public static ImageUploadResult Fail(string error) => new(null, error);
}

/// <summary>
/// Something that uses images chosen by the user and knows which ones (so that they are not deleted as unused).
/// </summary>
public interface IImageUsageSource
{
    /// <summary>
    /// Paths (in the web folder) of the images in use, including the ones that are not saved in a file yet.
    /// </summary>
    IEnumerable<string> GetImagePathsInUse();
}

/// <summary>
/// Saves the images the user chooses in the pages so that the overlays can show them later.
/// </summary>
/// <remarks>
/// Two ways to save an image:
/// <list type="bullet">
/// <item><see cref="SaveAsync"/>: straight to its final folder (for example the backgrounds).</item>
/// <item><see cref="StageAsync"/> then <see cref="Commit"/>: the image waits in the <c>temp</c> folder while the user is editing,
/// and goes to its final folder when the user saves (for example the images of a team, whose folder depends on the name of the team).</item>
/// </list>
/// Every image gets a new unique name: a file is never overwritten, and a browser (OBS for example) can never show an old
/// image kept in its cache for the same address. All the paths are relative to the web folder, like <c>data/teams/Skynet/logo-3fa9c1d2.png</c>.
/// </remarks>
public interface IImageStore
{
    /// <summary>
    /// Saves an image in the <c>temp</c> folder, to be moved to its final folder later with <see cref="Commit"/>.
    /// </summary>
    /// <param name="file">File chosen by the user</param>
    /// <param name="allowedExtensions">Formats accepted (<see cref="ImageFormats.All"/> when null)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task<ImageUploadResult> StageAsync(IBrowserFile file, IReadOnlyCollection<string>? allowedExtensions = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves an image straight in its final folder. The name of the file is the name chosen by the user, cleaned, plus a unique part.
    /// </summary>
    /// <param name="file">File chosen by the user</param>
    /// <param name="folder">Final folder, relative to the web folder (for example <c>data/backgrounds</c>)</param>
    /// <param name="allowedExtensions">Formats accepted (<see cref="ImageFormats.All"/> when null)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task<ImageUploadResult> SaveAsync(IBrowserFile file, string folder, IReadOnlyCollection<string>? allowedExtensions = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Puts an image in its final folder.
    /// An image in <c>temp</c> is moved, an image of another folder is copied, an image already in the folder is left as it is.
    /// </summary>
    /// <param name="webPath">Path of the image (empty: nothing to do)</param>
    /// <param name="folder">Final folder, relative to the web folder</param>
    /// <param name="baseName">Name of the file, without extension: a unique part is added</param>
    /// <returns>New path of the image, empty when the image does not exist (or is not an image)</returns>
    string Commit(string? webPath, string folder, string baseName);

    /// <summary>
    /// Deletes the images of a folder that nothing uses any more: an image is kept when a JSON file of
    /// <paramref name="referenceFolder"/> mentions it, or when it is in <paramref name="inUse"/>. An empty folder is removed.
    /// </summary>
    /// <param name="folder">Folder to clean, relative to the web folder</param>
    /// <param name="referenceFolder">Folder (and sub-folders) of the JSON files that can use the images</param>
    /// <param name="inUse">Paths of the images in use that are not in a file yet</param>
    /// <param name="canDelete">Receives the name of a file and says whether the application may delete it
    /// (so that a file put there by hand is kept). Every image when null.</param>
    /// <returns>Number of images deleted</returns>
    int RemoveUnreferenced(string folder, string referenceFolder, IEnumerable<string> inUse, Func<string, bool>? canDelete = null);

    /// <summary>
    /// Deletes the old images of the <c>temp</c> folder, except the ones that are in use.
    /// </summary>
    /// <param name="maxAge">Age from which an image is deleted</param>
    /// <param name="inUse">Paths of the images in use</param>
    /// <returns>Number of images deleted</returns>
    int CleanupTemporary(TimeSpan maxAge, IEnumerable<string> inUse);
}
