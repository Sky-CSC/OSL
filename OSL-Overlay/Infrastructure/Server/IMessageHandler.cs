using Newtonsoft.Json.Linq;

namespace OSL_Overlay.Infrastructure.Server
{
    /// <summary>
    /// Handles one type of message received from OSL-Server.
    /// A handler is registered as <c>IMessageHandler</c> and takes the services it needs in its constructor.
    /// </summary>
    public interface IMessageHandler
    {
        /// <summary>
        /// Type of message this handler processes
        /// </summary>
        string Type { get; }

        /// <summary>
        /// Processes a message of this type
        /// </summary>
        /// <param name="jsonData">Data of the message</param>
        /// <returns>Task</returns>
        Task HandleAsync(JToken jsonData);
    }
}
