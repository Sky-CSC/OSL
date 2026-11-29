using OSL_RGDP.Schema.Riot;
using OSL_Server.Services;
using OSL_Utils;
using OSL_Utils.WebSocket;

namespace OSL_Server.WebSocketServer.Handlers
{
    /// <summary>
    /// Handler for the MessageTypes.EndGameMatch message type.
    /// </summary>
    /// <remarks>
    /// The client sends the id of a match: the handler gets the match from the Riot API
    /// and broadcasts it to all clients.
    /// </remarks>
    public sealed class EndGameMatchHandler(RiotApiAccessor riotApi)
        : RiotApiMessageHandler<long>(MessageTypes.EndGameMatch, riotApi)
    {
        /// <inheritdoc />
        protected override async Task OnMessageAsync(WebSocketServer server, OSL_RGDP.RiotGameDeveloperPortal rgdp, long matchId)
        {
            HandlerLogger.Log(LoggingLevel.INFO, nameof(OnMessageAsync), $"🌍 End Game received: Match id :{matchId}");

            // Get data from OSL_RGDP
            MatchDto? match = rgdp.Match.Match(matchId);
            if (match == null)
            {
                HandlerLogger.Log(LoggingLevel.ERROR, nameof(OnMessageAsync), "⚠️ Match data is null");
                return;
            }

            await server.BroadcastAsync(MessageTypes.EndGameMatch, match);
        }
    }
}
