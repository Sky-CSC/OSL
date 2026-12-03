using OSL_Overlay.Features.GameHistory.Data;
using OSL_Overlay.Infrastructure.Server;
using OSL_RGDP.WebSocketResponse;
using OSL_Utils.WebSocket;

namespace OSL_Overlay.Features.Fearless.Data
{
    /// <summary>
    /// Handler for the "fearlessGameMatch" message type: the match asked for a game of the series.
    /// </summary>
    public sealed class FearlessMatchHandler(FearlessDataService dataService, GameHistoryService history)
        : JsonMessageHandler<FearlessMatchDto>(MessageTypes.FearlessGameMatch, "Fearless match management")
    {
        /// <inheritdoc />
        protected override void OnMessage(FearlessMatchDto data)
        {
            history.Record(data.Match.Info.GameId, GameHistorySource.Server);
            dataService.SetGame(data);
        }
    }
}
