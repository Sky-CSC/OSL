using Microsoft.AspNetCore.Components.Forms;
using System.Security.Cryptography;
using Logger = OSL_Utils.Logger;
using LoggingLevel = OSL_Utils.LoggingLevel;

namespace OSL_UI.Images;

/// <summary>
/// <see cref="IImageStore"/> that saves the images in the web folder of the application (<c>wwwroot</c>).
/// </summary>
public sealed class ImageStore : IImageStore
{
    /// <summary>Folder of the images that wait for their final folder.</summary>
    public const string TempFolder = "temp";

    /// <summary>Maximum size of an image (10 MB).</summary>
    public const long MaxSize = 10 * 1024 * 1024;

    private static readonly Logger _logger = new("ImageStore");

    private readonly string _root;
    private readonly string _rootWithSeparator;

    /// <summary>
    /// Creates the store.
    /// </summary>
    /// <param name="webRootPath">Full path of the web folder (<c>IWebHostEnvironment.WebRootPath</c>)</param>
    public ImageStore(string webRootPath)
    {
        _root = Path.GetFullPath(webRootPath);
        _rootWithSeparator = _root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
    }

    /// <inheritdoc />
    public Task<ImageUploadResult> StageAsync(IBrowserFile file, IReadOnlyCollection<string>? allowedExtensions = null, CancellationToken cancellationToken = default) =>
        StoreAsync(file, TempFolder, nameWithoutExtension: null, allowedExtensions, cancellationToken);

    /// <inheritdoc />
    public Task<ImageUploadResult> SaveAsync(IBrowserFile file, string folder, IReadOnlyCollection<string>? allowedExtensions = null, CancellationToken cancellationToken = default) =>
        StoreAsync(file, folder, Path.GetFileNameWithoutExtension(file.Name), allowedExtensions, cancellationToken);

    /// <inheritdoc />
    public string Commit(string? webPath, string folder, string baseName)
    {
        if (string.IsNullOrWhiteSpace(webPath))
            return "";

        if (!TryResolve(webPath, out string source) || !File.Exists(source) || !ImageFormats.IsImage(source))
        {
            _logger.Log(LoggingLevel.WARN, nameof(Commit), $"Image '{webPath}' not found: it is not saved");
            return "";
        }

        string destinationFolder = ResolveFolder(folder);

        // Already in its folder: nothing to do, the address stays the same
        if (IsSameFolder(Path.GetDirectoryName(source)!, destinationFolder))
            return ToWebPath(source);

        Directory.CreateDirectory(destinationFolder);
        string destination = Path.Combine(destinationFolder, UniqueFileName(ImageNames.FileBase(baseName), Path.GetExtension(source).ToLowerInvariant()));

        // An image of temp is not needed there any more, any other image still belongs to its first folder
        if (IsSameFolder(Path.GetDirectoryName(source)!, ResolveFolder(TempFolder)))
            File.Move(source, destination);
        else
            File.Copy(source, destination);

        return ToWebPath(destination);
    }

    /// <inheritdoc />
    public int RemoveUnreferenced(string folder, string referenceFolder, IEnumerable<string> inUse, Func<string, bool>? canDelete = null)
    {
        try
        {
            string directory = ResolveFolder(folder);
            if (!Directory.Exists(directory))
                return 0;

            // Text of every JSON file that can use an image. If one cannot be read nothing is deleted: better an unused image than a missing one.
            var references = new List<string>();
            string referenceDirectory = ResolveFolder(referenceFolder);
            if (Directory.Exists(referenceDirectory))
            {
                foreach (string json in Directory.EnumerateFiles(referenceDirectory, "*.json", SearchOption.AllDirectories))
                    references.Add(File.ReadAllText(json));
            }

            HashSet<string> used = ToNormalizedSet(inUse);
            int deleted = 0;
            foreach (string file in Directory.EnumerateFiles(directory))
            {
                if (!ImageFormats.IsImage(file) || canDelete?.Invoke(Path.GetFileName(file)) == false)
                    continue;

                string webPath = ToWebPath(file);
                if (used.Contains(webPath) || references.Any(text => text.Contains(webPath, StringComparison.OrdinalIgnoreCase)))
                    continue;

                File.Delete(file);
                deleted++;
            }

            // A folder left empty (team renamed for example) is not kept
            if (!Directory.EnumerateFileSystemEntries(directory).Any())
                Directory.Delete(directory);

            if (deleted > 0)
                _logger.Log(LoggingLevel.INFO, nameof(RemoveUnreferenced), $"{deleted} unused image(s) deleted from {folder}");

            return deleted;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            _logger.Log(LoggingLevel.WARN, nameof(RemoveUnreferenced), $"{folder} not cleaned: {ex.Message}");
            return 0;
        }
    }

    /// <inheritdoc />
    public int CleanupTemporary(TimeSpan maxAge, IEnumerable<string> inUse)
    {
        string directory = ResolveFolder(TempFolder);
        if (!Directory.Exists(directory))
            return 0;

        HashSet<string> used = ToNormalizedSet(inUse);
        int deleted = 0;
        foreach (string file in Directory.EnumerateFiles(directory))
        {
            try
            {
                if (used.Contains(ToWebPath(file)) || DateTime.UtcNow - File.GetLastWriteTimeUtc(file) < maxAge)
                    continue;

                File.Delete(file);
                deleted++;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // In use or protected: it will be tried again at the next cleanup
                _logger.Log(LoggingLevel.WARN, nameof(CleanupTemporary), $"{file} not deleted : {ex.Message}");
            }
        }

        if (deleted > 0)
            _logger.Log(LoggingLevel.INFO, nameof(CleanupTemporary), $"{deleted} old temporary image(s) deleted");

        return deleted;
    }

    private async Task<ImageUploadResult> StoreAsync(IBrowserFile file, string folder, string? nameWithoutExtension, IReadOnlyCollection<string>? allowedExtensions, CancellationToken cancellationToken)
    {
        IReadOnlyCollection<string> allowed = allowedExtensions ?? ImageFormats.All;

        string extension = Path.GetExtension(file.Name).ToLowerInvariant();
        if (!allowed.Contains(extension))
            return ImageUploadResult.Fail($"Unsupported format. Allowed: {string.Join(", ", allowed)}.");

        if (file.Size > MaxSize)
            return ImageUploadResult.Fail($"Image too large ({MaxSize / (1024 * 1024)} MB max).");

        string directory = ResolveFolder(folder);
        Directory.CreateDirectory(directory);

        // temp: a random name. Other folders: the name of the user, cleaned, and a unique part.
        string fileName = nameWithoutExtension is null
            ? $"{Guid.NewGuid():N}{extension}"
            : UniqueFileName(ImageNames.FileBase(nameWithoutExtension), extension);
        string fullPath = Path.Combine(directory, fileName);

        try
        {
            await using FileStream output = File.Create(fullPath);
            await using Stream input = file.OpenReadStream(MaxSize, cancellationToken);
            await input.CopyToAsync(output, cancellationToken);
        }
        catch (IOException ex)
        {
            TryDelete(fullPath);
            _logger.Log(LoggingLevel.ERROR, nameof(StoreAsync), $"Image {file.Name} not saved: {ex.Message}");
            return ImageUploadResult.Fail($"The image could not be imported: {ex.Message}");
        }
        catch (OperationCanceledException)
        {
            TryDelete(fullPath);
            throw;
        }

        return new ImageUploadResult(ToWebPath(fullPath), null);
    }

    private static string UniqueFileName(string baseName, string extension) =>
        $"{baseName}-{Convert.ToHexString(RandomNumberGenerator.GetBytes(4)).ToLowerInvariant()}{extension}";

    /// <summary>Full path of a folder of the web folder. Throws when the folder is not inside it (never the case for the names built by the application).</summary>
    private string ResolveFolder(string folder)
    {
        string full = Path.GetFullPath(Path.Combine(_root, Normalize(folder)));
        if (!full.StartsWith(_rootWithSeparator, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException($"The folder '{folder}' is not inside the web folder", nameof(folder));

        return full;
    }

    /// <summary>Full path of a file of the web folder, false when the path leaves it.</summary>
    private bool TryResolve(string webPath, out string fullPath)
    {
        fullPath = string.Empty;
        string normalized = Normalize(webPath);
        if (normalized.Length == 0)
            return false;

        string full = Path.GetFullPath(Path.Combine(_root, normalized));
        if (!full.StartsWith(_rootWithSeparator, StringComparison.OrdinalIgnoreCase))
            return false;

        fullPath = full;
        return true;
    }

    private static string Normalize(string path) => path.Replace('\\', '/').Trim().TrimStart('/');

    /// <summary>Path relative to the web folder, with "/" (the form stored in the files and used in the pages).</summary>
    private string ToWebPath(string fullPath) =>
        Path.GetRelativePath(_root, fullPath).Replace('\\', '/');

    private HashSet<string> ToNormalizedSet(IEnumerable<string> paths) =>
        new(paths.Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => TryResolve(p, out string full) ? ToWebPath(full) : Normalize(p)), StringComparer.OrdinalIgnoreCase);

    private static bool IsSameFolder(string first, string second) =>
        string.Equals(Path.GetFullPath(first).TrimEnd(Path.DirectorySeparatorChar), Path.GetFullPath(second).TrimEnd(Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase);

    private static void TryDelete(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Nothing more to do
        }
    }
}
