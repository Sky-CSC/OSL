using Newtonsoft.Json;
using OSL_Server.Schema;
using OSL_Utils;

namespace OSL_Server.Services
{
    /// <summary>
    /// The Riot API key: keeps it in memory and in its file, and masks it for the logs.
    /// </summary>
    /// <remarks>
    /// The file can be edited by hand while the server is running: <see cref="Reload"/> reads it again
    /// only when it was modified since the last time.
    /// </remarks>
    public sealed class RiotApiKeyStore
    {
        private static readonly Logger _logger = new("RiotApiKeyStore");

        /// <summary>File that keeps the key between two runs.</summary>
        private const string ConfigPath = "./Services/RiotGameDevelopementPortalConfig.json";

        private readonly object _lock = new();
        private RiotGameDevelopementPortalConfig _config = new();

        /// <summary>Last modification of the file, as it was when it was read or written by this class.</summary>
        private DateTime _lastWriteTimeUtc = DateTime.MinValue;

        /// <summary>
        /// Raised when the key was changed with <see cref="Update"/>. (Not raised when the file was edited by hand: <see cref="Reload"/> tells it.)
        /// </summary>
        public event Action? KeyChanged;

        /// <summary>
        /// The Riot API key (empty when there is none).
        /// </summary>
        public string ApiKey
        {
            get
            {
                lock (_lock)
                {
                    return _config.ApiKey;
                }
            }
        }

        /// <summary>
        /// Reads the key file again when it changed since the last time.
        /// </summary>
        /// <returns>True when the key is not the same as before</returns>
        public bool Reload()
        {
            lock (_lock)
            {
                // No file: the key stays as it is
                if (!System.IO.File.Exists(ConfigPath))
                    return false;

                DateTime writeTime = System.IO.File.GetLastWriteTimeUtc(ConfigPath);
                if (writeTime == _lastWriteTimeUtc)
                    return false;

                string previousKey = _config.ApiKey;

                RiotGameDevelopementPortalConfig? config = Read();
                if (config == null)
                {
                    // The file cannot be used: start again with an empty key
                    _config = new RiotGameDevelopementPortalConfig { ApiKey = "" };
                    Persist();
                    return previousKey != _config.ApiKey;
                }

                _config = config;
                _lastWriteTimeUtc = writeTime;
                _logger.Log(LoggingLevel.DEBUG, nameof(Reload), $"Riot Game Development Portal Api key is {Mask(_config.ApiKey)}");
                return previousKey != _config.ApiKey;
            }
        }

        /// <summary>
        /// Changes the key and saves it in the file.
        /// </summary>
        /// <param name="apiKey">New key</param>
        /// <returns>True when the key was not the same as before</returns>
        public bool Update(string apiKey)
        {
            lock (_lock)
            {
                if (_config.ApiKey == apiKey)
                    return false;

                _config.ApiKey = apiKey;
                Persist();
            }

            // Outside the lock: the listeners can read the key
            KeyChanged?.Invoke();
            return true;
        }

        /// <summary>
        /// Hides a key to write it in the logs: only the start and the end are kept.
        /// </summary>
        /// <param name="apiKey">Api key</param>
        /// <returns>Text that can be logged</returns>
        public static string Mask(string? apiKey)
        {
            if (string.IsNullOrEmpty(apiKey))
                return "empty";

            return apiKey.Length <= 12 ? "****" : $"{apiKey[..6]}****{apiKey[^4..]}";
        }

        private RiotGameDevelopementPortalConfig? Read()
        {
            string? json = OSL_Utils.File.Read(ConfigPath);
            if (json == null)
                return null;

            try
            {
                var config = JsonConvert.DeserializeObject<RiotGameDevelopementPortalConfig>(json);
                if (config != null)
                    config.ApiKey ??= "";

                return config;
            }
            catch (JsonException ex)
            {
                _logger.Log(LoggingLevel.ERROR, nameof(Read), $"Error deserializing {ConfigPath}: {ex.Message}");
                return null;
            }
        }

        private void Persist()
        {
            OSL_Utils.File.Write(ConfigPath, JsonConvert.SerializeObject(_config));
            _lastWriteTimeUtc = System.IO.File.Exists(ConfigPath) ? System.IO.File.GetLastWriteTimeUtc(ConfigPath) : DateTime.MinValue;
            _logger.Log(LoggingLevel.INFO, nameof(Persist), $"Riot Game Development Portal Api key written ({Mask(_config.ApiKey)})");
        }
    }
}
