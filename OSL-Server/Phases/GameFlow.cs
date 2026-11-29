using OSL_Lcu;
using OSL_Lcu.Schema.Lcu;
using OSL_Server.WebSocketServer;
using OSL_Utils;

namespace OSL_Server.Phases
{
    /// <summary>
    /// Retrieves and syncs the game flow phase from the League Client to a WebSocket server.
    /// </summary>
    /// <param name="lcuEndpoints">LCU API</param>
    /// <param name="wsServer">Web socket server</param>
    /// <param name="champSelect">Reads the champ select, used while the phase is ChampSelect</param>
    /// <param name="endGame">Reads the end of the game, used when the phase is EndOfGame</param>
    public class GameFlow(LcuEndpoints lcuEndpoints, WebSocketServer.WebSocketServer wsServer, ChampSelect champSelect, EndGame endGame)
    {
        private static readonly Logger _logger = new("GameFlow");

        private readonly LcuEndpoints _lcuEndpoints = lcuEndpoints;
        private readonly WebSocketServer.WebSocketServer _wsServer = wsServer;
        private LolGameflowGameflowPhase? _phase;
        private bool _samePhase = false;

        /// <summary>
        /// Updates the WebSocket server with the current game flow phase from the League Client.
        /// </summary>
        public async Task<LolGameflowGameflowPhase?> SyncGameflowPhaseAsync()
        {
            try
            {
                // Retrieve the current game flow phase from the League Client
                var gameflowPhase = await _lcuEndpoints.GetGameflowPhaseAsync();
                if (gameflowPhase == null)
                {
                    _logger.Log(LoggingLevel.ERROR, "SyncGameflowPhaseAsync()", "❌ Failed to retrieve game flow phase.");
                    return null;
                }
                // DEBUG: the phase is read every second, the changes are logged by InPhaseAsync
                _logger.Log(LoggingLevel.DEBUG, "SyncGameflowPhaseAsync()", $"📊 Gameflow Phase: {gameflowPhase}");
                // Send the game flow phase to the WebSocket server
                await _wsServer.SetGameFlowPhaseAsync(gameflowPhase);
                return gameflowPhase;
            }
            catch (Exception ex)
            {
                _logger.Log(LoggingLevel.ERROR, "SyncGameflowPhaseAsync()", $"❌ {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Manages actions based on the current game flow phase.
        /// </summary>
        /// <param name="phase">Phase in progress</param>
        public async Task InPhaseAsync(LolGameflowGameflowPhase? phase)
        {
            // Check if the phase has changed
            if (_phase != phase)
            {
                _phase = phase;
                _samePhase = false;
                _logger.Log(LoggingLevel.INFO, "InPhaseAsync()", $"📊 In phase: {phase}");
            }
            else
            {
                _samePhase = true;
            }

            switch (phase)
            {
                case LolGameflowGameflowPhase.ChampSelect:
                    // Handle Champ Select data
                    await champSelect.SyncChampSelectAsync();
                    break;
                case LolGameflowGameflowPhase.InProgress:
                    // Handle In Progress data
                    break;
                case LolGameflowGameflowPhase.EndOfGame:
                    // Handle End Game data
                    if (!_samePhase)
                        await endGame.SyncEndGameAsync();
                    break;
                default:
                    _logger.Log(LoggingLevel.DEBUG, "InPhaseAsync()", $"⚠️ Phase without action: {phase}");
                    break;
            }
        }
    }
}
