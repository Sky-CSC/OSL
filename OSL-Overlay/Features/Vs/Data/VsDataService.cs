using OSL_Overlay.Infrastructure;

namespace OSL_Overlay.Features.Vs.Data
{
    /// <summary>
    /// Text between the two teams shown by the overlays.
    /// </summary>
    /// <param name="Text">Text (e.g. "VS")</param>
    public sealed record VsData(string Text);

    /// <summary>
    /// Versus information. A change is shown on the overlays immediately.
    /// </summary>
    public sealed class VsDataService : IChangeNotifier
    {
        private volatile VsData _data = new("VS");

        /// <summary>
        /// Current text. It is a snapshot: it never changes, read it once per render.
        /// </summary>
        public VsData Data => _data;

        /// <inheritdoc />
        public event Action? OnChange;

        /// <summary>
        /// Tell the page and the overlays that the text changed
        /// </summary>
        public void NotifyChanged() => OnChange?.Invoke();

        /// <summary>
        /// Change the text
        /// </summary>
        public void UpdateText(string text)
        {
            _data = new VsData(text);
            NotifyChanged();
        }
    }
}
