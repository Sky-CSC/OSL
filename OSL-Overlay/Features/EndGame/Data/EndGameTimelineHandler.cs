using OSL_Overlay.Infrastructure.Server;
using OSL_RGDP.Schema.Riot;
using OSL_Utils.WebSocket;

namespace OSL_Overlay.Features.EndGame.Data
{
    /// <summary>
    /// Handler for the "endGameTimeline" message type.
    /// </summary>
    public sealed class EndGameTimelineHandler(EndGameDataService dataService)
        : JsonMessageHandler<TimelineDto>(MessageTypes.EndGameTimeline, "EndGame timeline management")
    {
        /// <inheritdoc />
        protected override void OnMessage(TimelineDto data) => dataService.SetTimeline(data);
    }
}
