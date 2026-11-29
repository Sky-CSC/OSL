using OSL_Overlay.GameFlow.Rune;
using OSL_RGDP.Schema.Riot;
using OSL_Utils.WebSocket;

namespace OSL_Overlay.Infrastructure.Server.Handlers
{
    /// <summary>
    /// Handler for the "spectatorCurentGameInfoByRiotId" message type (runes of the players of the current game).
    /// </summary>
    public sealed class RuneSpectatorCurentGameInfoByRiotId(RuneState state)
        : JsonMessageHandler<CurrentGameInfo>(MessageTypes.SpectatorCurentGameInfoByRiotId, "Runes match management")
    {
        /// <inheritdoc />
        protected override void OnMessage(CurrentGameInfo data) => state.SetRunesSpectatorCurentGameInfo(data);
    }
}
