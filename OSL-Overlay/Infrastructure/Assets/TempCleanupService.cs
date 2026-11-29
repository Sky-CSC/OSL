using OSL_UI.Images;
using Logger = OSL_Utils.Logger;
using LoggingLevel = OSL_Utils.LoggingLevel;

namespace OSL_Overlay.Infrastructure.Assets;

/// <summary>
/// Removes the old images of <c>wwwroot/temp</c>. An image chosen in a page waits there until the user saves
/// (then it is moved to its final folder). What stays for days was never saved: it is deleted, except when
/// something still uses it (a team sent to the overlays without being saved for example).
/// </summary>
public sealed class TempCleanupService(IImageStore images, IEnumerable<IImageUsageSource> usageSources) : BackgroundService
{
    private static readonly Logger _logger = new("TempCleanupService");

    /// <summary>A file this old is no longer needed.</summary>
    private static readonly TimeSpan _maxAge = TimeSpan.FromDays(7);

    private static readonly TimeSpan _period = TimeSpan.FromHours(24);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Never delay the start of the host.
        await Task.Yield();

        using var timer = new PeriodicTimer(_period);
        do
        {
            Cleanup();
        }
        while (await WaitNextAsync(timer, stoppingToken));
    }

    private static async Task<bool> WaitNextAsync(PeriodicTimer timer, CancellationToken stoppingToken)
    {
        try
        {
            return await timer.WaitForNextTickAsync(stoppingToken);
        }
        catch (OperationCanceledException)
        {
            return false;
        }
    }

    private void Cleanup()
    {
        try
        {
            images.CleanupTemporary(_maxAge, usageSources.SelectMany(source => source.GetImagePathsInUse()));
        }
        catch (Exception ex)
        {
            // A failed cleanup must never stop the application: it is tried again the next day
            _logger.Log(LoggingLevel.WARN, nameof(Cleanup), $"Cleanup failed: {ex.Message}");
        }
    }
}
