using Newtonsoft.Json;

namespace OSL_Utils.WebSocket
{
    public static class WebSocketConfigService
    {
        private static readonly Logger _logger = new("WebSocketConfigService");

        public static WebSocketConfig Load(string configPath)
        {
            WebSocketConfig Config = new();
            if (!File.Exist(configPath))
            {
                return Config;
            }

            try
            {
                var json = File.Read(configPath);
                Config = JsonConvert.DeserializeObject<WebSocketConfig>(json) ?? new WebSocketConfig();
                Config.Token = [.. (Config.Token ?? []).Distinct()];
                _logger.Log(LoggingLevel.DEBUG, nameof(Load), $"Configuration loaded successfully: {configPath}");
            }
            catch (Exception ex)
            {
                _logger.Log(LoggingLevel.ERROR, nameof(Load), $"Failed to load configuration: {ex}");
            }

            return Config;
        }

        /// <summary>
        /// Makes sure the server has at least one token to accept clients.
        /// When there is none, a new random one is generated and the configuration is saved: no token is shipped with
        /// the application, so that two installations never share the same secret.
        /// </summary>
        /// <param name="config">Configuration of the server</param>
        /// <param name="configPath">Path of the configuration file</param>
        /// <returns>True when a token was generated</returns>
        public static bool EnsureToken(WebSocketConfig config, string configPath)
        {
            config.Token ??= [];
            if (config.Token.Count > 0)
                return false;

            config.Token.Add(Generator.GenerateToken());

            string? directory = System.IO.Path.GetDirectoryName(configPath);
            if (!string.IsNullOrEmpty(directory))
                System.IO.Directory.CreateDirectory(directory);

            SaveSocketConfig(config, configPath);
            // The token itself is never written in the logs
            _logger.Log(LoggingLevel.INFO, nameof(EnsureToken), "No token in the configuration: a new one was generated and saved");
            return true;
        }

        /// <summary>
        /// Saves the WebSocket configuration to file.
        /// </summary>
        /// <param name="config"></param>
        /// <param name="configPath"></param>
        public static void SaveSocketConfig(WebSocketConfig config, string configPath)
        {
            var json = JsonConvert.SerializeObject(config, Formatting.Indented);
            File.Write(configPath, json);
        }
    }
}
