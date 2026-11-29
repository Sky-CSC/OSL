using OSL_RGDP;

namespace OSL_Server.Services
{
    /// <summary>
    /// Gives access to the Riot API (<see cref="RiotGameDeveloperPortal"/>) to the services that need it.
    /// </summary>
    /// <remarks>
    /// The Riot API can only be created when the League Client is running (the region comes from it), so it is created by
    /// <see cref="LeagueClient"/> and published here. The message handlers read it from here: they do not depend on
    /// <see cref="LeagueClient"/>, which would create a loop (WebSocketServer → handlers → LeagueClient → WebSocketServer).
    /// </remarks>
    public sealed class RiotApiAccessor
    {
        private volatile RiotGameDeveloperPortal? _current;

        /// <summary>
        /// The Riot API, or null while the League Client has not been detected yet: callers must check it before use.
        /// </summary>
        public RiotGameDeveloperPortal? Current => _current;

        /// <summary>
        /// Publish the Riot API created for the region of the player.
        /// </summary>
        /// <param name="rgdp">Riot API</param>
        public void Set(RiotGameDeveloperPortal rgdp) => _current = rgdp;
    }
}
