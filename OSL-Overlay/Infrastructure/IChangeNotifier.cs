namespace OSL_Overlay.Infrastructure
{
    /// <summary>
    /// Something that tells when it has changed (a data service, a style store...).
    /// The overlay views subscribe to it to render again.
    /// </summary>
    public interface IChangeNotifier
    {
        /// <summary>
        /// Raised after each change. It can be raised from any thread.
        /// </summary>
        event Action? OnChange;
    }
}
