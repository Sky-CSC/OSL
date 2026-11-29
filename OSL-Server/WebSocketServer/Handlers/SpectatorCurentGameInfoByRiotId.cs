using OSL_RGDP.Schema.Riot;
using OSL_Server.Services;
using OSL_Utils;
using OSL_Utils.WebSocket;

namespace OSL_Server.WebSocketServer.Handlers
{
    /// <summary>
    /// Handler for the MessageTypes.SpectatorCurentGameInfoByRiotId message type.
    /// </summary>
    /// <remarks>
    /// The client sends a Riot id (<c>gameName#tagLine</c>): the handler gets the game in progress of this player
    /// from the Riot API and broadcasts it to all clients.
    /// </remarks>
    public sealed class SpectatorCurentGameInfoByRiotId(RiotApiAccessor riotApi)
        : RiotApiMessageHandler<string>(MessageTypes.SpectatorCurentGameInfoByRiotId, riotApi)
    {
        /// <inheritdoc />
        protected override async Task OnMessageAsync(WebSocketServer server, OSL_RGDP.RiotGameDeveloperPortal rgdp, string riotIdText)
        {
            // Riot id: "gameName#tagLine"
            string[] riotId = riotIdText.Split('#', 2, StringSplitOptions.TrimEntries);
            if (riotId.Length != 2 || string.IsNullOrEmpty(riotId[0]) || string.IsNullOrEmpty(riotId[1]))
            {
                HandlerLogger.Log(LoggingLevel.WARN, nameof(OnMessageAsync), $"⚠️ The Riot id must look like gameName#tagLine: {riotIdText}");
                return;
            }
            string gameName = riotId[0];
            string tagLine = riotId[1];
            HandlerLogger.Log(LoggingLevel.INFO, nameof(OnMessageAsync), $"🌍 Rune received: Riot id :{gameName}#{tagLine}");

            // Get data from OSL_RGDP
            AccountDto? accountDto = rgdp.Account.ByRiotId(gameName, tagLine);
            if (accountDto == null)
            {
                HandlerLogger.Log(LoggingLevel.ERROR, nameof(OnMessageAsync), "⚠️ Account dto data is null");
                return;
            }

            CurrentGameInfo? curentGame = rgdp.Spectator.BySummoner(accountDto.Puuid);
            if (curentGame == null)
            {
                HandlerLogger.Log(LoggingLevel.ERROR, nameof(OnMessageAsync), "⚠️ Curent game data is null");
                return;
            }

            await server.BroadcastAsync(MessageTypes.SpectatorCurentGameInfoByRiotId, curentGame);
        }
    }
}
