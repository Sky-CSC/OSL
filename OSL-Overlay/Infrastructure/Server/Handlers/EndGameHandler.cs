using OSL_Utils;
using OSL_Utils.WebSocket;
using Newtonsoft.Json.Linq;

namespace OSL_Overlay.Infrastructure.Server.Handlers
{
    /// <summary>
    /// Handler for "endGame" messages.
    /// </summary>
    /// <remarks>
    /// Nothing uses these data yet (the end of game screens use "endGameMatch" and "endGameTimeline"): the handler only exists
    /// so that the message is known, and the data are not converted. When they are needed, derive from
    /// <see cref="JsonMessageHandler{TPayload}"/> with <c>LolEndOfGameEndOfGameStats</c>.
    /// </remarks>
    public sealed class EndGameHandler : IMessageHandler
    {
        private static readonly Logger _logger = new("EndGameHandler");

        /// <inheritdoc />
        public string Type => MessageTypes.EndGame;

        /// <inheritdoc />
        public Task HandleAsync(JToken jsonData)
        {
            _logger.Log(LoggingLevel.DEBUG, nameof(HandleAsync), "🎯 EndGame message ignored (not used yet)");
            return Task.CompletedTask;
        }
    }
}
