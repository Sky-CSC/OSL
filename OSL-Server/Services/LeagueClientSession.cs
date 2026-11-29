using OSL_Lcu;
using OSL_Lcu.Schema.Lcu;
using OSL_RGDP;
using OSL_RGDP.Schema.Riot;
using OSL_Server.Phases;
using OSL_Utils;

namespace OSL_Server.Services
{
    /// <summary>
    /// What happens while the League Client is running: connection to the LCU API, region of the player, Riot API,
    /// then the game phases are read until the League Client closes.
    /// </summary>
    /// <remarks>
    /// A session is created for each run of the League Client and is never reused: the port and the password of the LCU API
    /// change every time, and the phases keep their own state. This is why its objects are created here and not by the
    /// dependency injection: they live exactly as long as the session.
    /// </remarks>
    /// <param name="leagueClientProcess">Name of the League Client process</param>
    /// <param name="keyStore">The Riot API key</param>
    /// <param name="riotApi">Where the Riot API is published for the message handlers</param>
    /// <param name="wsServer">Web socket server</param>
    public sealed class LeagueClientSession(string leagueClientProcess, RiotApiKeyStore keyStore, RiotApiAccessor riotApi, WebSocketServer.WebSocketServer wsServer)
    {
        private static readonly Logger _logger = new("LeagueClientSession");

        /// <summary>
        /// Raised once the Riot API is created and tested: the status of the Riot API, or null when the key is not valid.
        /// </summary>
        public event Action<PlatformDataDto?>? RiotApiChecked;

        /// <summary>
        /// Runs the session. It ends when the League Client stops answering, or when <paramref name="token"/> is cancelled.
        /// </summary>
        /// <param name="token">Cancellation token (stop of the application, restart requested)</param>
        public async Task RunAsync(CancellationToken token)
        {
            // One HTTP client for the whole session
            using var lcu = new LeagueClientUpdate(leagueClientProcess);
            var lcuEndpoints = new LcuEndpoints(lcu);

            // The region of the player: the League Client can need some time before it answers
            string region = await WaitForRegionAsync(new RegionLocale(lcuEndpoints, wsServer), token);

            // Riot API
            var rgdp = new RiotGameDeveloperPortal(new OSL_RGDP.Schema.RiotGameDeveloperPortalConfig(keyStore.ApiKey, region.ToLowerInvariant()));
            riotApi.Set(rgdp);
            // The status of the Riot API tells whether the key is valid
            RiotApiChecked?.Invoke(rgdp.Status.GetStatus());

            // Game phases, read until the League Client closes
            var champSelect = new ChampSelect(lcuEndpoints, wsServer);
            var endGame = new EndGame(lcuEndpoints, wsServer, rgdp);
            var gameFlow = new GameFlow(lcuEndpoints, wsServer, champSelect, endGame);

            LolGameflowGameflowPhase? phase;
            while ((phase = await gameFlow.SyncGameflowPhaseAsync()) != null)
            {
                // If we are in specific game flow phase make one thing by phase
                await gameFlow.InPhaseAsync(phase);
                // Wait to avoid a loop that is too fast
                await Task.Delay(1000, token);
            }
        }

        /// <summary>
        /// Waits until the League Client gives the region of the player.
        /// </summary>
        private static async Task<string> WaitForRegionAsync(RegionLocale regionLocale, CancellationToken token)
        {
            bool waitingLogged = false;
            while (true)
            {
                string? region = (await regionLocale.SyncRegionLocaleAsync())?.AppContext?.UserRegion;
                if (!string.IsNullOrEmpty(region))
                    return region;

                // Only once: the wait can last a while
                if (!waitingLogged)
                {
                    _logger.Log(LoggingLevel.INFO, nameof(WaitForRegionAsync), "Waiting for the LCU API to start");
                    waitingLogged = true;
                }
                await Task.Delay(2000, token);
            }
        }
    }
}
