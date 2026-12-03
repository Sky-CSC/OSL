using Newtonsoft.Json;

namespace OSL_Overlay.Features.GameHistory.Data
{
    /// <summary>
    /// One game id kept in the history, with the moment it was entered or received.
    /// </summary>
    public sealed class GameHistoryEntry
    {
        /// <summary>Id of the game (without the region prefix)</summary>
        [JsonProperty("gameId")]
        public long GameId { get; init; }

        /// <summary>Moment the id was entered or received (with the offset of the computer that recorded it)</summary>
        [JsonProperty("recordedAt")]
        public DateTimeOffset RecordedAt { get; init; }

        /// <summary>Where the id comes from</summary>
        [JsonProperty("source")]
        public GameHistorySource Source { get; init; }

        /// <summary>Free note of the user about the game (null when there is none)</summary>
        [JsonProperty("information", NullValueHandling = NullValueHandling.Ignore)]
        public string? Information { get; init; }
    }
}
