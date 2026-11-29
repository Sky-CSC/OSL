using OSL_Utils;
using System.Net.Http.Headers;
using System.Text;

namespace OSL_Lcu
{
    /// <summary>
    /// Management of the requests sent to the LCU API.
    /// One instance is created for each run of the League Client: the port and the password of the lockfile do not change during this time,
    /// so a single <see cref="HttpClient"/> is created and reused for all the requests (a client for each request would use a new connection each time).
    /// </summary>
    public sealed class LeagueClientUpdate : IDisposable
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly Logger _logger = new("LeagueClientUpdate");

        /// <summary>
        /// Maximum time to wait for an answer of the League Client.
        /// </summary>
        private static readonly TimeSpan _requestTimeout = TimeSpan.FromSeconds(10);

        /// <summary>
        /// Lock file data
        /// </summary>
        private readonly LockFile _lockFile;

        /// <summary>
        /// The only client used for all the requests of this instance.
        /// </summary>
        private readonly HttpClient _client;

        /// <summary>
        /// Prepare the access to the LCU API.
        /// </summary>
        /// <param name="leagueClientProcessName">League process</param>
        public LeagueClientUpdate(string leagueClientProcessName)
        {
            _lockFile = new LockFile(leagueClientProcessName);

            // The League Client uses a certificate signed by Riot: it is not known by the system.
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };

            _client = new HttpClient(handler, disposeHandler: true)
            {
                Timeout = _requestTimeout
            };
            _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            string auth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"riot:{_lockFile.Password}"));
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", auth);
        }

        /// <summary>
        /// LCU API async request
        /// </summary>
        /// <param name="requestName">Path of request</param>
        /// <returns>Data of request, or null when the request failed</returns>
        public async Task<string?> RequestAsync(string requestName)
        {
            try
            {
                string urlRequest = $"{_lockFile.Protocol}://127.0.0.1:{_lockFile.Port}{requestName}";

                using var response = await _client.GetAsync(urlRequest);
                response.EnsureSuccessStatusCode();

                string content = await response.Content.ReadAsStringAsync();
                // DEBUG: the phase is polled every second, an INFO log would fill the log file.
                _logger.Log(LoggingLevel.DEBUG, nameof(RequestAsync), $"Request {urlRequest} successful");
                return content;
            }
            catch (Exception e)
            {
                _logger.Log(LoggingLevel.ERROR, nameof(RequestAsync), $"Request {requestName} failed: {e.Message}");
                return null;
            }
        }

        /// <inheritdoc />
        public void Dispose() => _client.Dispose();
    }
}
