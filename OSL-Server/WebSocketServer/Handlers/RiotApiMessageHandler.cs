using OSL_RGDP;
using OSL_Server.Services;
using OSL_Utils;

namespace OSL_Server.WebSocketServer.Handlers
{
    /// <summary>
    /// Base class of the handlers that need the Riot API. It checks that the API is available
    /// (it is created when the League Client is detected) before the handler is called.
    /// </summary>
    /// <typeparam name="TPayload">Type of the payload sent by the clients</typeparam>
    /// <param name="type">Message type handled (see <c>MessageTypes</c>)</param>
    /// <param name="riotApi">Access to the Riot API</param>
    public abstract class RiotApiMessageHandler<TPayload>(string type, RiotApiAccessor riotApi) : JsonMessageHandler<TPayload>(type) where TPayload : notnull
    {
        /// <inheritdoc />
        protected sealed override async Task OnMessageAsync(WebSocketServer server, TPayload payload)
        {
            RiotGameDeveloperPortal? rgdp = riotApi.Current;
            if (rgdp is null)
            {
                HandlerLogger.Log(LoggingLevel.WARN, nameof(OnMessageAsync), "⚠️ Riot API not ready: the League Client is not running yet");
                return;
            }

            await OnMessageAsync(server, rgdp, payload);
        }

        /// <summary>
        /// Handle a message whose payload is valid, when the Riot API is available.
        /// </summary>
        /// <param name="server">The WebSocket server (to answer the clients)</param>
        /// <param name="rgdp">The Riot API</param>
        /// <param name="payload">Payload of the message</param>
        protected abstract Task OnMessageAsync(WebSocketServer server, RiotGameDeveloperPortal rgdp, TPayload payload);
    }
}
