using Newtonsoft.Json;
using System.Buffers;
using System.Net.WebSockets;
using System.Text;
using SystemWebSocket = System.Net.WebSockets.WebSocket;

namespace OSL_Utils.WebSocket
{
    /// <summary>
    /// A message received is larger than the size allowed.
    /// </summary>
    public sealed class WebSocketMessageTooBigException(int maxBytes)
        : IOException($"Message larger than {maxBytes} bytes")
    {
    }

    /// <summary>
    /// What OSL-Server and OSL-Overlay do the same way on a WebSocket: read a whole text message, close a socket,
    /// and build the standard message <c>{"type": ..., "data": ...}</c>.
    /// </summary>
    public static class WebSocketTransport
    {
        /// <summary>
        /// Time given to the other side to answer a close frame.
        /// </summary>
        private static readonly TimeSpan _closeTimeout = TimeSpan.FromSeconds(2);

        /// <summary>
        /// Standard message {"type": ..., "data": ...}
        /// </summary>
        private sealed class Envelope
        {
            [JsonProperty("type")]
            public string Type { get; init; } = string.Empty;

            [JsonProperty("data")]
            public object? Data { get; init; }
        }

        /// <summary>
        /// Reads one complete text message (it can arrive in several frames).
        /// </summary>
        /// <param name="socket">Socket to read</param>
        /// <param name="maxBytes">Maximum size of the message, in bytes</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The text, or null when the other side closed the connection</returns>
        /// <exception cref="WebSocketMessageTooBigException">The message is larger than <paramref name="maxBytes"/></exception>
        public static async Task<string?> ReadTextMessageAsync(SystemWebSocket socket, int maxBytes, CancellationToken cancellationToken)
        {
            byte[] buffer = ArrayPool<byte>.Shared.Rent(16 * 1024);
            try
            {
                var message = new ArrayBufferWriter<byte>(4096);
                ValueWebSocketReceiveResult result;
                do
                {
                    result = await socket.ReceiveAsync(buffer.AsMemory(), cancellationToken).ConfigureAwait(false);
                    if (result.MessageType == WebSocketMessageType.Close)
                        return null;

                    if (message.WrittenCount + result.Count > maxBytes)
                        throw new WebSocketMessageTooBigException(maxBytes);

                    message.Write(buffer.AsSpan(0, result.Count));
                }
                while (!result.EndOfMessage);

                return Encoding.UTF8.GetString(message.WrittenSpan);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }
        }

        /// <summary>
        /// Closes a socket politely, without ever throwing: when the other side is already gone there is nothing left to do.
        /// </summary>
        /// <param name="socket">Socket to close</param>
        /// <param name="status">Reason of the close</param>
        /// <param name="description">Text sent with the close frame</param>
        public static async Task CloseQuietlyAsync(SystemWebSocket socket, WebSocketCloseStatus status, string description)
        {
            if (socket.State is not (WebSocketState.Open or WebSocketState.CloseReceived))
                return;

            try
            {
                using var timeout = new CancellationTokenSource(_closeTimeout);
                await socket.CloseAsync(status, description, timeout.Token).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is WebSocketException or OperationCanceledException or ObjectDisposedException)
            {
                // The other side is already gone.
            }
        }

        /// <summary>
        /// Builds the standard message {"type": ..., "data": ...} as UTF-8 bytes, ready to send.
        /// </summary>
        /// <param name="type">Type of the message (see <see cref="MessageTypes"/>)</param>
        /// <param name="data">Data of the message</param>
        /// <returns>The message serialised</returns>
        public static byte[] Serialize(string type, object? data) =>
            Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(new Envelope { Type = type, Data = data }));
    }
}
