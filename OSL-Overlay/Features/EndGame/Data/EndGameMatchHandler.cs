using OSL_Overlay.Features.GameHistory.Data;
using OSL_Overlay.Infrastructure.Server;
using OSL_RGDP.Schema.Riot;
using OSL_Utils.WebSocket;

namespace OSL_Overlay.Features.EndGame.Data
{
    /// <summary>
    /// Handler for the "endGameMatch" message type.
    /// </summary>
    public sealed class EndGameMatchHandler(EndGameDataService dataService, GameHistoryService history)
        : JsonMessageHandler<MatchDto>(MessageTypes.EndGameMatch, "EndGame match management")
    {
        /// <inheritdoc />
        protected override void OnMessage(MatchDto data)
        {
            history.Record(data.Info.GameId, GameHistorySource.Server);
            dataService.SetMatch(data);
        }
    }
}
