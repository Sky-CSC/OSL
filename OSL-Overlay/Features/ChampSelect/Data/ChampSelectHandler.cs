using OSL_Lcu.Schema.Lcu;
using OSL_Overlay.Infrastructure.Server;
using OSL_Utils.WebSocket;

namespace OSL_Overlay.Features.ChampSelect.Data
{
    /// <summary>
    /// Handler for the "champSelect" message type.
    /// </summary>
    public sealed class ChampSelectHandler(ChampSelectDataService dataService)
        : JsonMessageHandler<ChampSelectSession>(MessageTypes.ChampSelect, "Champ Select management")
    {
        /// <inheritdoc />
        protected override void OnMessage(ChampSelectSession data) => dataService.ManageSession(data);
    }
}
