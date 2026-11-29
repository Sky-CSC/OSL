using Newtonsoft.Json.Linq;
using OSL_Utils;

namespace OSL_Overlay.Infrastructure.Server
{
    /// <summary>
    /// Links the WebSocket client to the handlers, then connects it to OSL-Server when the application starts.
    /// The client does not know the handlers: this is what lets a handler take the services it needs
    /// (some of them use the client to send requests) without a circular dependency.
    /// </summary>
    public sealed class ServerConnectionService : IHostedService
    {
        private static readonly Logger _logger = new("ServerConnectionService");

        private readonly WebSocketClient _client;
        private readonly Dictionary<string, IMessageHandler> _handlers = new(StringComparer.Ordinal);

        public ServerConnectionService(WebSocketClient client, IEnumerable<IMessageHandler> handlers)
        {
            _client = client;

            foreach (IMessageHandler handler in handlers)
            {
                if (!_handlers.TryAdd(handler.Type, handler))
                    _logger.Log(LoggingLevel.WARN, nameof(ServerConnectionService), $"⚠️ Several handlers for '{handler.Type}', only the first one is used");
            }
        }

        /// <inheritdoc />
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _client.MessageReceived += DispatchAsync;
            await _client.ConnectAsync().ConfigureAwait(false);
        }

        /// <inheritdoc />
        public Task StopAsync(CancellationToken cancellationToken)
        {
            _client.MessageReceived -= DispatchAsync;
            return Task.CompletedTask;
        }

        /// <summary>
        /// Gives a message to the handler of its type.
        /// </summary>
        private async Task DispatchAsync(string type, JToken? data)
        {
            if (!_handlers.TryGetValue(type, out IMessageHandler? handler))
            {
                _logger.Log(LoggingLevel.WARN, nameof(DispatchAsync), $"⚠️ No handler for message type '{type}'");
                return;
            }

            if (data is null)
            {
                _logger.Log(LoggingLevel.WARN, nameof(DispatchAsync), $"⚠️ Message '{type}' without data");
                return;
            }

            try
            {
                await handler.HandleAsync(data).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _logger.Log(LoggingLevel.ERROR, nameof(DispatchAsync), $"❌ Handler '{type}' failed : {ex}");
            }
        }
    }
}
