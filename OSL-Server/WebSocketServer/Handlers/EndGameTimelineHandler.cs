using OSL_RGDP.Schema.Riot;
using OSL_Server.Services;
using OSL_Utils;
using OSL_Utils.WebSocket;

namespace OSL_Server.WebSocketServer.Handlers
{
    /// <summary>
    /// Handler for the MessageTypes.EndGameTimeline message type.
    /// </summary>
    /// <remarks>
    /// The client sends the id of a match: the handler gets the timeline of the match from the Riot API
    /// and broadcasts it to all clients.
    /// </remarks>
    public sealed class EndGameTimelineHandler(RiotApiAccessor riotApi)
        : RiotApiMessageHandler<long>(MessageTypes.EndGameTimeline, riotApi)
    {
        /// <inheritdoc />
        protected override async Task OnMessageAsync(WebSocketServer server, OSL_RGDP.RiotGameDeveloperPortal rgdp, long matchId)
        {
            HandlerLogger.Log(LoggingLevel.INFO, nameof(OnMessageAsync), $"🌍 End Game received: Timeline of match id :{matchId}");

            // Get data from OSL_RGDP
            TimelineDto? timeline = rgdp.Match.Timeline(matchId);
            if (timeline == null)
            {
                HandlerLogger.Log(LoggingLevel.ERROR, nameof(OnMessageAsync), "⚠️ Timeline data is null");
                return;
            }

            await server.BroadcastAsync(MessageTypes.EndGameTimeline, timeline);
        }
    }
}
