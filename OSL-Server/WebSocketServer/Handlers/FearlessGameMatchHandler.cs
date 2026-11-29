using OSL_RGDP.Schema.Riot;
using OSL_RGDP.WebSocketResponse;
using OSL_Server.Services;
using OSL_Utils;
using OSL_Utils.WebSocket;

namespace OSL_Server.WebSocketServer.Handlers
{
    /// <summary>
    /// Handler for the MessageTypes.FearlessGameMatch message type.
    /// </summary>
    /// <remarks>
    /// The client sends the id of a match and the index of the game in the series: the handler gets the match
    /// from the Riot API and broadcasts it to all clients.
    /// </remarks>
    public sealed class FearlessGameMatchHandler(RiotApiAccessor riotApi)
        : RiotApiMessageHandler<FearlessMatchId>(MessageTypes.FearlessGameMatch, riotApi)
    {
        /// <inheritdoc />
        protected override async Task OnMessageAsync(WebSocketServer server, OSL_RGDP.RiotGameDeveloperPortal rgdp, FearlessMatchId request)
        {
            HandlerLogger.Log(LoggingLevel.INFO, nameof(OnMessageAsync), $"🌍 Fearless received: Match id :{request.MatchId}, Index {request.Index}");

            // Get data from OSL_RGDP
            MatchDto? match = rgdp.Match.Match(request.MatchId);
            if (match == null)
            {
                HandlerLogger.Log(LoggingLevel.ERROR, nameof(OnMessageAsync), "⚠️ Match data is null");
                return;
            }

            FearlessMatchDto response = new(request.Index, match);
            await server.BroadcastAsync(MessageTypes.FearlessGameMatch, response);
        }
    }
}
