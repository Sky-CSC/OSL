using Newtonsoft.Json.Linq;
using OSL_Utils;

namespace OSL_Overlay.Infrastructure.Server
{
    /// <summary>
    /// Base class of the handlers whose message carries one object: it converts the data of the message,
    /// ignores an empty one and logs the reception. The handler only has to say what to do with the object.
    /// </summary>
    /// <remarks>
    /// An exception (data that cannot be converted, error of the handler) is logged by <see cref="ServerConnectionService"/>.
    /// </remarks>
    /// <typeparam name="TPayload">Type of the object sent by OSL-Server</typeparam>
    /// <param name="type">Type of message this handler processes (see <c>MessageTypes</c>)</param>
    /// <param name="description">Text logged at each reception (null: nothing is logged)</param>
    public abstract class JsonMessageHandler<TPayload>(string type, string? description = null) : IMessageHandler where TPayload : class
    {
        /// <summary>
        /// Logger named after the handler.
        /// </summary>
        protected Logger HandlerLogger { get; } = new(type);

        /// <inheritdoc />
        public string Type { get; } = type;

        /// <inheritdoc />
        public Task HandleAsync(JToken jsonData)
        {
            if (description is not null)
                HandlerLogger.Log(LoggingLevel.INFO, nameof(HandleAsync), $"🎯 {description}");

            TPayload? payload = jsonData.ToObject<TPayload>();
            if (payload is null)
            {
                HandlerLogger.Log(LoggingLevel.WARN, nameof(HandleAsync), $"⚠️ Message '{Type}' without usable data");
                return Task.CompletedTask;
            }

            return OnMessageAsync(payload);
        }

        /// <summary>
        /// Processes the object of the message. By default it calls <see cref="OnMessage"/>:
        /// override this method only when the handler has to wait for something.
        /// </summary>
        /// <param name="payload">Object sent by OSL-Server</param>
        protected virtual Task OnMessageAsync(TPayload payload)
        {
            OnMessage(payload);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Processes the object of the message (synchronous handlers).
        /// </summary>
        /// <param name="payload">Object sent by OSL-Server</param>
        protected virtual void OnMessage(TPayload payload)
        {
        }
    }
}
