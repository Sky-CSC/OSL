using Newtonsoft.Json;
using OSL_Lcu.Schema.Lcu;
using OSL_Utils;

namespace OSL_Lcu
{
    /// <summary>
    /// Get endpoints data
    /// </summary>
    /// <param name="lcu">League Client</param>
    public class LcuEndpoints(LeagueClientUpdate lcu)
    {
        /// <summary>
        /// The logger
        /// </summary>
        private static readonly Logger _logger = new("LeagueClientEndpoints");

        /// <summary>
        /// League client
        /// </summary>
        private readonly LeagueClientUpdate _lcu = lcu;

        /// <summary>
        /// Get the current region and locale configuration.
        /// </summary>
        /// <returns>Region locales data</returns>
        public Task<LolPublishingContentPubHubConfig?> GetRegionLocaleAsync()
            => GetAsync<LolPublishingContentPubHubConfig>("/lol-publishing-content/v1/listeners/pubhub-config", nameof(GetRegionLocaleAsync));

        /// <summary>
        ///  Get the current game flow phase.
        /// </summary>
        /// <returns>Game flow phase</returns>
        public Task<LolGameflowGameflowPhase?> GetGameflowPhaseAsync()
            // Nullable<enum> on purpose: "no answer" must be null, not the first value of the enum
            => GetAsync<LolGameflowGameflowPhase?>("/lol-gameflow/v1/gameflow-phase", nameof(GetGameflowPhaseAsync));

        /// <summary>
        /// Get the current champ select session details.
        /// </summary>
        /// <returns>Champ select data</returns>
        public Task<ChampSelectSession?> GetChampSelectAsync()
            => GetAsync<ChampSelectSession>("/lol-champ-select/v1/session", nameof(GetChampSelectAsync));

        /// <summary>
        /// Get the stats of the game that has just ended.
        /// </summary>
        /// <returns>End of game data</returns>
        public Task<LolEndOfGameEndOfGameStats?> GetEndGameAsync()
            => GetAsync<LolEndOfGameEndOfGameStats>("/lol-end-of-game/v1/eog-stats-block", nameof(GetEndGameAsync));

        /// <summary>
        /// Get summoner data by puuid.
        /// </summary>
        /// <param name="puuid">Puuid of the summoner</param>
        /// <returns>Summoner data</returns>
        public Task<LolSummonerSummoner?> GetSummonerByPuuidAsync(string puuid)
            => GetAsync<LolSummonerSummoner>($"/lol-summoner/v1/summoners-by-puuid-cached/{puuid}", nameof(GetSummonerByPuuidAsync));

        /// <summary>
        /// Get summoner data by summoner id.
        /// </summary>
        /// <param name="id">Id of the summoner</param>
        /// <returns>Summoner data</returns>
        public Task<LolSummonerSummoner?> GetSummonerByIdAsync(Int64 id)
            => GetAsync<LolSummonerSummoner>($"/lol-summoner/v1/summoners/{id}", nameof(GetSummonerByIdAsync));

        /// <summary>
        /// Send a request to the LCU API and convert the answer.
        /// </summary>
        /// <typeparam name="T">Type of the data expected</typeparam>
        /// <param name="path">Path of the request</param>
        /// <param name="caller">Name of the public method (for the logs)</param>
        /// <returns>The data, or null when the request failed or the answer is empty</returns>
        private async Task<T?> GetAsync<T>(string path, string caller)
        {
            try
            {
                string? json = await _lcu.RequestAsync(path);

                if (string.IsNullOrEmpty(json))
                    return default;

                return JsonConvert.DeserializeObject<T>(json);
            }
            catch (Exception ex)
            {
                _logger.Log(LoggingLevel.ERROR, caller, $"❌ {ex.Message}");
                return default;
            }
        }
    }
}
