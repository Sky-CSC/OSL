using OSL_Overlay.Infrastructure;
using System.Globalization;

namespace OSL_Overlay.Features.Phase.Data
{
    /// <summary>
    /// Phase of the tournament shown by the overlays.
    /// </summary>
    /// <param name="Phase">Phase (e.g. "Swiss Group - Round 1")</param>
    /// <param name="Event">Event (e.g. "2026 OSL 2.1.1")</param>
    /// <param name="Date">Date (e.g. "03 Juill")</param>
    public sealed record PhaseData(string Phase, string Event, string Date);

    /// <summary>
    /// Phase information. A change is shown on the overlays immediately.
    /// </summary>
    public sealed class PhaseDataService : IChangeNotifier
    {
        private readonly object _lock = new();
        private volatile PhaseData _data = new("Swiss Group - Round 1", "OSL 2.3.0", DateTime.Now.ToString("dd MMM", CultureInfo.GetCultureInfo("en-US")));

        /// <summary>
        /// Current phase. It is a snapshot: it never changes, read it once per render.
        /// </summary>
        public PhaseData Data => _data;

        /// <inheritdoc />
        public event Action? OnChange;

        /// <summary>
        /// Tell the page and the overlays that the phase changed
        /// </summary>
        public void NotifyChanged() => OnChange?.Invoke();

        /// <summary>
        /// Change the phase
        /// </summary>
        public void UpdatePhaseText(string text)
        {
            lock (_lock)
            {
                _data = _data with { Phase = text };
            }
            NotifyChanged();
        }

        /// <summary>
        /// Change the event
        /// </summary>
        public void UpdateEventText(string text)
        {
            lock (_lock)
            {
                _data = _data with { Event = text };
            }
            NotifyChanged();
        }

        /// <summary>
        /// Change the date
        /// </summary>
        public void UpdateDateText(string text)
        {
            lock (_lock)
            {
                _data = _data with { Date = text };
            }
            NotifyChanged();
        }
    }
}
