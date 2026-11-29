using Newtonsoft.Json;
using OSL_Utils;

namespace OSL_Server.WebSocketServer.Handlers
{
    /// <summary>
    /// Base class of the handlers that receive a payload of a known type.
    /// It checks and converts the payload, logs the problems and never lets an exception go back to the receive loop:
    /// the handlers only have to write what is specific to their message.
    /// </summary>
    /// <typeparam name="TPayload">Type of the payload sent by the clients (a <see cref="string"/> is used as is, the other types are read from JSON)</typeparam>
    /// <param name="type">Message type handled (see <c>MessageTypes</c>)</param>
    public abstract class JsonMessageHandler<TPayload>(string type) : IMessageHandler where TPayload : notnull
    {
        /// <summary>
        /// Logger named after the handler.
        /// </summary>
        protected Logger HandlerLogger { get; } = new(type);

        /// <inheritdoc />
        public string Type { get; } = type;

        /// <inheritdoc />
        public async Task HandleAsync(WebSocketServer server, System.Net.WebSockets.WebSocket client, object? rawData)
        {
            try
            {
                if (rawData is null)
                {
                    HandlerLogger.Log(LoggingLevel.WARN, nameof(HandleAsync), "⚠️ Received null data");
                    return;
                }

                TPayload? payload;
                try
                {
                    payload = Parse(rawData);
                }
                catch (JsonException ex)
                {
                    HandlerLogger.Log(LoggingLevel.WARN, nameof(HandleAsync), $"⚠️ The data does not have the expected format ({typeof(TPayload).Name}): {ex.Message}");
                    return;
                }

                if (payload is null)
                {
                    HandlerLogger.Log(LoggingLevel.WARN, nameof(HandleAsync), "⚠️ Deserialized data is null");
                    return;
                }

                await OnMessageAsync(server, payload);
            }
            catch (Exception ex)
            {
                HandlerLogger.Log(LoggingLevel.ERROR, nameof(HandleAsync), $"❌ Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Handle a message whose payload is valid.
        /// </summary>
        /// <param name="server">The WebSocket server (to answer the clients)</param>
        /// <param name="payload">Payload of the message</param>
        protected abstract Task OnMessageAsync(WebSocketServer server, TPayload payload);

        private static TPayload? Parse(object rawData)
        {
            string text = rawData.ToString() ?? string.Empty;

            if (typeof(TPayload) == typeof(string))
                return (TPayload)(object)text;

            return JsonConvert.DeserializeObject<TPayload>(text);
        }
    }
}
