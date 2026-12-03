using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace OSL_Overlay.Features.GameHistory.Data
{
    /// <summary>
    /// Where a game id of the history comes from.
    /// </summary>
    [JsonConverter(typeof(StringEnumConverter))]
    public enum GameHistorySource
    {
        /// <summary>Received from OSL-Server (end of game, Fearless...)</summary>
        Server,

        /// <summary>Entered by hand by the user</summary>
        Manual
    }
}
