using OSL_CDragon;
using OSL_Overlay.Infrastructure;

namespace OSL_Overlay.Features.Patch.Data
{
    /// <summary>
    /// Patch shown by the overlays.
    /// </summary>
    /// <param name="Text">Text before the version (e.g. "Patch")</param>
    /// <param name="Version">Version of the patch (e.g. "15.20")</param>
    public sealed record PatchData(string Text, string Version);

    /// <summary>
    /// Patch information. A change is shown on the overlays immediately.
    /// </summary>
    public sealed class PatchDataService : IChangeNotifier
    {
        private readonly CDragon _cdragon;
        private readonly object _lock = new();
        private volatile PatchData _data;

        /// <summary>
        /// Current patch. It is a snapshot: it never changes, read it once per render.
        /// </summary>
        public PatchData Data => _data;

        /// <inheritdoc />
        public event Action? OnChange;

        public PatchDataService(CDragon cdragon)
        {
            _cdragon = cdragon;
            _data = new PatchData("Patch", _cdragon.GetPatchVersion());

            // On the first launch the assets are downloaded in the background: the version is known later.
            _cdragon.Updated += OnAssetsUpdated;
        }

        private void OnAssetsUpdated()
        {
            lock (_lock)
            {
                // Only fills the version while it is unknown, a version set by the user is never overwritten.
                if (!string.IsNullOrEmpty(_data.Version))
                    return;

                _data = _data with { Version = _cdragon.GetPatchVersion() };
            }
            NotifyChanged();
        }

        /// <summary>
        /// Tell the page and the overlays that the patch changed
        /// </summary>
        public void NotifyChanged() => OnChange?.Invoke();

        /// <summary>
        /// Change the text before the version
        /// </summary>
        public void UpdateText(string text)
        {
            lock (_lock)
            {
                _data = _data with { Text = text };
            }
            NotifyChanged();
        }

        /// <summary>
        /// Change the version of the patch
        /// </summary>
        public void UpdatePatch(string version)
        {
            lock (_lock)
            {
                _data = _data with { Version = version };
            }
            NotifyChanged();
        }
    }
}
