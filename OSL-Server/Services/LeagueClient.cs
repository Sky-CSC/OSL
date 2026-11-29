using Microsoft.Extensions.Options;
using OSL_Server.Schema;
using OSL_Utils;
using System.Diagnostics;

namespace OSL_Server.Services
{
    /// <summary>
    /// League Client service to monitor the League of Legends client: it detects when the client is running and starts a
    /// <see cref="LeagueClientSession"/> for each run. What the pages show is kept in <see cref="LeagueClientState"/>.
    /// </summary>
    public class LeagueClient : BackgroundService
    {
        private static readonly Logger _logger = new("LeagueClient");

        private readonly LeagueClientConfig _leagueClientConfig;
        private readonly RiotApiKeyStore _keyStore;
        private readonly LeagueClientState _state;
        private readonly WebSocketServer.WebSocketServer _wsServer;
        private readonly RiotApiAccessor _riotApi;

        // Read and written from several threads (the service loop and the key changes): volatile
        private volatile CancellationTokenSource? _restartCts;

        /// <summary>Last state written in the logs, so that only the changes are logged.</summary>
        private bool? _lastLoggedRunning;

        /// <summary>
        /// League Client service constructor.
        /// </summary>
        /// <param name="leagueClientConfig">League client config</param>
        /// <param name="keyStore">The Riot API key</param>
        /// <param name="state">State shown in the pages</param>
        /// <param name="wsServer">Web socket server</param>
        /// <param name="riotApi">Where the Riot API is published for the message handlers</param>
        public LeagueClient(IOptions<LeagueClientConfig> leagueClientConfig, RiotApiKeyStore keyStore, LeagueClientState state, WebSocketServer.WebSocketServer wsServer, RiotApiAccessor riotApi)
        {
            _leagueClientConfig = leagueClientConfig.Value;
            _keyStore = keyStore;
            _state = state;
            _wsServer = wsServer;
            _riotApi = riotApi;

            // A new key (typed in the Riot API page) is used by starting again
            _keyStore.KeyChanged += OnKeyChanged;
        }

        /// <summary>
        /// Execute the background service to monitor the League Client.
        /// </summary>
        /// <param name="stoppingToken"></param>
        /// <returns></returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var restartCts = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
                _restartCts = restartCts;

                try
                {
                    await RunAsync(restartCts.Token);
                    await Task.Delay(2000, restartCts.Token);
                }
                catch (OperationCanceledException)
                {
                    _logger.Log(LoggingLevel.DEBUG, nameof(ExecuteAsync), "Stop or restart requested");
                }
                catch (Exception ex)
                {
                    // An unexpected error must not stop the whole server: log it and start again
                    _logger.Log(LoggingLevel.ERROR, nameof(ExecuteAsync), $"Unexpected error, the service starts again: {ex.Message}");
                    try
                    {
                        await Task.Delay(2000, stoppingToken);
                    }
                    catch (OperationCanceledException)
                    {
                        // Stop requested
                    }
                }
                finally
                {
                    _restartCts = null;
                    restartCts.Dispose();
                }
            }
        }

        private async Task RunAsync(CancellationToken token)
        {
            // The key file can be edited by hand: a new key has to be tested again
            if (_keyStore.Reload())
                _state.ResetRiotApi();

            // Check if the League Client process is running
            bool running = IsLeagueClientRunning();
            _state.SetRunning(running);

            // Written only when it changes: this method runs every 2 seconds while the League Client is closed
            if (_lastLoggedRunning != running)
            {
                _lastLoggedRunning = running;
                _logger.Log(LoggingLevel.INFO, nameof(RunAsync), running
                    ? "League Client is running"
                    : $"League Client is not running (process {_leagueClientConfig.LeagueClientProcess})");
            }

            if (!running)
                return;

            // The League Client is running: connect to it and sync until it closes
            var session = new LeagueClientSession(_leagueClientConfig.LeagueClientProcess, _keyStore, _riotApi, _wsServer);
            // The result of a run that is being stopped is not the result of the new key: it is ignored
            session.RiotApiChecked += status =>
            {
                if (!token.IsCancellationRequested)
                    _state.SetRiotApi(status);
            };
            await session.RunAsync(token);
        }

        /// <summary>
        /// The key changed: forget the test of the previous key and stop the current run, the next one uses the new key.
        /// </summary>
        private void OnKeyChanged()
        {
            _logger.Log(LoggingLevel.INFO, nameof(OnKeyChanged), "Riot API key changed: restart");
            _state.ResetRiotApi();

            // Work on a copy: the service loop replaces the field as soon as the run is stopped
            try
            {
                _restartCts?.Cancel();
            }
            catch (ObjectDisposedException)
            {
                // The run was already stopped
            }
        }

        /// <summary>
        /// Check if the League Client process is running.
        /// </summary>
        /// <returns>True if is running</returns>
        private bool IsLeagueClientRunning()
        {
            Process[] processes = Process.GetProcessesByName(_leagueClientConfig.LeagueClientProcess);
            try
            {
                return processes.Length > 0;
            }
            finally
            {
                // The Process objects hold system handles
                foreach (Process process in processes)
                    process.Dispose();
            }
        }

        /// <inheritdoc />
        public override void Dispose()
        {
            _keyStore.KeyChanged -= OnKeyChanged;
            base.Dispose();
        }
    }
}
