using Newtonsoft.Json;
using OSL_Overlay.Infrastructure;
using OSL_Utils;
using OslFile = OSL_Utils.File;

namespace OSL_Overlay.Features.GameHistory.Data
{
    /// <summary>
    /// History of the game ids received from OSL-Server or entered by hand.
    /// The history is saved in a JSON file after each change, so it is still there when the application starts again.
    /// A game id is kept only once: recording an id that is already in the history changes nothing.
    /// </summary>
    public sealed class GameHistoryService : IChangeNotifier
    {
        /// <summary>Maximum length of the information of a game (longer text is cut)</summary>
        public const int MaxInformationLength = 200;

        private static readonly Logger _logger = new("GameHistoryService");

        private readonly string _filePath;
        private readonly object _lock = new();

        // The list is replaced at each change, never modified: a page that reads it is not disturbed by the WebSocket thread.
        private volatile IReadOnlyList<GameHistoryEntry> _entries = [];

        /// <summary>
        /// Entries of the history, the most recent first. It is a snapshot: read it once per render.
        /// </summary>
        public IReadOnlyList<GameHistoryEntry> Entries => _entries;

        /// <inheritdoc />
        public event Action? OnChange;

        /// <summary>
        /// Constructor: loads the history already saved, if any.
        /// </summary>
        /// <param name="filePath">File of the history</param>
        public GameHistoryService(string filePath)
        {
            _filePath = filePath;
            _entries = Load(filePath);
        }

        /// <summary>
        /// Add a game id to the history, with the current date and time.
        /// </summary>
        /// <param name="gameId">Id of the game (an id that is not positive is ignored)</param>
        /// <param name="source">Where the id comes from</param>
        /// <returns>True if the id was added, false if it was ignored or already in the history</returns>
        public bool Record(long gameId, GameHistorySource source)
        {
            if (gameId <= 0)
                return false;

            lock (_lock)
            {
                if (_entries.Any(e => e.GameId == gameId))
                    return false;

                GameHistoryEntry entry = new()
                {
                    GameId = gameId,
                    RecordedAt = DateTimeOffset.Now,
                    Source = source
                };

                _entries = [entry, .. _entries];
                Save();
            }

            _logger.Log(LoggingLevel.INFO, nameof(Record), $"🗂️ Game id {gameId} added to the history ({source})");
            OnChange?.Invoke();
            return true;
        }

        /// <summary>
        /// Change the information (free note) of a game of the history.
        /// </summary>
        /// <param name="gameId">Id of the game</param>
        /// <param name="information">New information (null or empty to clear it, cut to <see cref="MaxInformationLength"/>)</param>
        /// <returns>True if the information changed</returns>
        public bool UpdateInformation(long gameId, string? information)
        {
            string? value = string.IsNullOrWhiteSpace(information) ? null : information.Trim();
            if (value is { Length: > MaxInformationLength })
                value = value[..MaxInformationLength];

            lock (_lock)
            {
                GameHistoryEntry? current = _entries.FirstOrDefault(e => e.GameId == gameId);
                if (current is null || current.Information == value)
                    return false;

                GameHistoryEntry updated = new()
                {
                    GameId = current.GameId,
                    RecordedAt = current.RecordedAt,
                    Source = current.Source,
                    Information = value
                };

                _entries = [.. _entries.Select(e => e.GameId == gameId ? updated : e)];
                Save();
            }

            OnChange?.Invoke();
            return true;
        }

        /// <summary>
        /// Remove a game id from the history.
        /// </summary>
        /// <param name="gameId">Id of the game</param>
        /// <returns>True if the id was in the history</returns>
        public bool Remove(long gameId)
        {
            lock (_lock)
            {
                if (_entries.All(e => e.GameId != gameId))
                    return false;

                _entries = [.. _entries.Where(e => e.GameId != gameId)];
                Save();
            }

            OnChange?.Invoke();
            return true;
        }

        /// <summary>
        /// Remove all the game ids of the history.
        /// </summary>
        /// <returns>Number of game ids removed</returns>
        public int Clear()
        {
            int count;
            lock (_lock)
            {
                count = _entries.Count;
                if (count == 0)
                    return 0;

                _entries = [];
                Save();
            }

            OnChange?.Invoke();
            return count;
        }

        // ---------------------------------------------------------------------------------------------------------
        // File
        // ---------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Save the history in its file. Must be called under the lock.
        /// </summary>
        private void Save()
        {
            string? directory = System.IO.Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
                OSL_Utils.Directory.Create(directory);

            string json = JsonConvert.SerializeObject(_entries, Formatting.Indented);
            // The history stays correct in memory even if the file cannot be written (the error is logged by File.Write)
            OslFile.Write(_filePath, json);
        }

        private static IReadOnlyList<GameHistoryEntry> Load(string filePath)
        {
            if (!OslFile.Exist(filePath))
                return [];

            string? json = OslFile.Read(filePath);
            if (string.IsNullOrWhiteSpace(json))
                return [];

            try
            {
                List<GameHistoryEntry> entries = JsonConvert.DeserializeObject<List<GameHistoryEntry>>(json) ?? [];

                return [.. entries
                    .Where(e => e.GameId > 0)
                    .DistinctBy(e => e.GameId)
                    .OrderByDescending(e => e.RecordedAt)];
            }
            catch (JsonException ex)
            {
                // Keep a copy of the unreadable file: the next change would overwrite it
                string backup = filePath + ".bak";
                OslFile.Copy(filePath, backup, overwrite: true);
                _logger.Log(LoggingLevel.ERROR, nameof(Load), $"History unreadable, a copy was kept in {backup} : {ex.Message}");
                return [];
            }
        }
    }
}
