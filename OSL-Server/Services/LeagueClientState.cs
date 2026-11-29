using OSL_RGDP.Schema.Riot;

namespace OSL_Server.Services
{
    /// <summary>
    /// Result of the test of the Riot API key.
    /// </summary>
    public enum RiotApiKeyStatus
    {
        Valid,
        Invalid,
        NotTested
    }

    /// <summary>
    /// What the pages show about the League Client and the Riot API.
    /// </summary>
    /// <remarks>
    /// Only <see cref="LeagueClient"/> (the background service) changes this state; the pages read it and listen to <see cref="OnChange"/>.
    /// The pages never depend on the service itself.
    /// </remarks>
    public sealed class LeagueClientState
    {
        // Written by the background service, read by the pages: volatile
        private volatile bool _isRunning;
        private volatile RiotApiKeyStatus _riotApiKeyValid = RiotApiKeyStatus.NotTested;
        private volatile PlatformDataDto? _status;

        /// <summary>
        /// True while the League Client is running.
        /// </summary>
        public bool IsRunning => _isRunning;

        /// <summary>
        /// Result of the last test of the Riot API key.
        /// </summary>
        public RiotApiKeyStatus RiotApiKeyValid => _riotApiKeyValid;

        /// <summary>
        /// Status of the Riot API at the last test, null when the key is not valid or not tested.
        /// </summary>
        public PlatformDataDto? Status => _status;

        /// <summary>
        /// Raised when something shown in the pages changed.
        /// </summary>
        public event Action? OnChange;

        /// <summary>
        /// Tells the pages that the state changed.
        /// </summary>
        public void NotifyChanged() => OnChange?.Invoke();

        /// <summary>
        /// The League Client started or stopped.
        /// </summary>
        /// <param name="running">True when it is running</param>
        public void SetRunning(bool running)
        {
            if (_isRunning == running)
                return;

            _isRunning = running;
            NotifyChanged();
        }

        /// <summary>
        /// The Riot API key was tested.
        /// </summary>
        /// <param name="status">Status of the Riot API, null when the key is not valid</param>
        public void SetRiotApi(PlatformDataDto? status)
        {
            _status = status;
            _riotApiKeyValid = status == null ? RiotApiKeyStatus.Invalid : RiotApiKeyStatus.Valid;
            NotifyChanged();
        }

        /// <summary>
        /// The key changed: the previous test does not tell anything about the new key any more.
        /// </summary>
        public void ResetRiotApi()
        {
            if (_riotApiKeyValid == RiotApiKeyStatus.NotTested && _status == null)
                return;

            _status = null;
            _riotApiKeyValid = RiotApiKeyStatus.NotTested;
            NotifyChanged();
        }
    }
}
