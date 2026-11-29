using Microsoft.AspNetCore.Components;
using OSL_Overlay.Infrastructure;

namespace OSL_Overlay.Shared.Overlay
{
    /// <summary>
    /// Base of the Display pages of the overlays.
    /// It renders the page again each time one of its sources (data service, style store) changes,
    /// and unsubscribes when the page is disposed.
    /// <code>
    /// @inherits OverlayView
    /// @inject FearlessDataService Data
    /// @inject StyleStore&lt;FearlessView2Style&gt; Style
    /// @code {
    ///     protected override IEnumerable&lt;IChangeNotifier&gt; Sources =&gt; [Data, Style];
    /// }
    /// </code>
    /// </summary>
    public abstract class OverlayView : ComponentBase, IDisposable
    {
        private IChangeNotifier[] _sources = [];
        private bool _disposed;

        /// <summary>
        /// What the page listens to. Read once, when the page is initialized.
        /// </summary>
        protected abstract IEnumerable<IChangeNotifier> Sources { get; }

        /// <summary>
        /// Called when a source changed, before the page renders again (e.g. to pick again an item of the data).
        /// It is not called on the render thread: do not use the components here.
        /// </summary>
        protected virtual void OnSourceChanged()
        {
        }

        /// <inheritdoc />
        protected override void OnInitialized()
        {
            _sources = Sources.ToArray();
            foreach (var source in _sources)
                source.OnChange += HandleSourceChanged;
        }

        private void HandleSourceChanged()
        {
            if (_disposed)
                return;

            OnSourceChanged();
            _ = InvokeAsync(StateHasChanged);
        }

        /// <inheritdoc />
        public virtual void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
            foreach (var source in _sources)
                source.OnChange -= HandleSourceChanged;
        }
    }
}
