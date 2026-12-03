using OSL_CDragon;
using OSL_Overlay.Features.GameHistory.Data;
using OSL_Overlay.Infrastructure;
using OSL_Overlay.Infrastructure.Server;
using OSL_RGDP.WebSocketResponse;
using OSL_Utils.WebSocket;

namespace OSL_Overlay.Features.Fearless.Data
{
    /// <summary>
    /// Games of the Fearless series.
    /// It holds only data: the style is in the style stores, and the champion images are found when they are drawn.
    /// </summary>
    public sealed class FearlessDataService : IChangeNotifier
    {
        private readonly WebSocketClient _client;
        private readonly CDragon _cdragon;
        private readonly GameHistoryService _history;
        private readonly object _lock = new();

        // The list is replaced at each change, never modified: a page that reads it is not disturbed by the WebSocket thread.
        private volatile IReadOnlyList<FearlessGame> _games = [];

        /// <summary>
        /// Games of the series, in order. It is a snapshot: read it once per render.
        /// </summary>
        public IReadOnlyList<FearlessGame> Games => _games;

        /// <inheritdoc />
        public event Action? OnChange;

        public FearlessDataService(WebSocketClient client, CDragon cdragon, GameHistoryService history)
        {
            _client = client;
            _cdragon = cdragon;
            _history = history;
            // Assets are downloaded in the background: the images drawn before are empty, so the views must render again.
            _cdragon.Updated += () => OnChange?.Invoke();
        }

        /// <summary>
        /// Path of the square image of a champion (empty when unknown or not downloaded yet).
        /// </summary>
        public string GetChampionImage(int championId) => _cdragon.GetChampionSquare(championId);

        /// <summary>
        /// Ask OSL-Server for the data of a match, to set a game of the series.
        /// </summary>
        /// <param name="matchId">Id of the match</param>
        /// <param name="index">Index of the game (0 = first game)</param>
        public async Task RequestMatchAsync(long matchId, int index)
        {
            // The id entered by hand is kept even if OSL-Server does not answer
            _history.Record(matchId, GameHistorySource.Manual);
            FearlessMatchId fearlessMatchId = new(matchId, index);
            await _client.SendAsync(MessageTypes.FearlessGameMatch, fearlessMatchId);
        }

        /// <summary>
        /// Set a game from the match data (answer of OSL-Server, or champions set by hand).
        /// The game replaces the one at the same index, or is added at the end.
        /// </summary>
        /// <param name="fearlessMatchDto">Index of the game and the match</param>
        public void SetGame(FearlessMatchDto fearlessMatchDto)
        {
            if (fearlessMatchDto.Index < 0)
                return;

            List<int> blue = [];
            List<int> red = [];
            foreach (var player in fearlessMatchDto.Match.Info.Participants)
            {
                if (player.TeamId == 100)
                    blue.Add(player.ChampionId);
                else
                    red.Add(player.ChampionId);
            }

            FearlessGame game = new(fearlessMatchDto.Match.Info.GameId, new FearlessTeam(blue), new FearlessTeam(red));

            lock (_lock)
            {
                List<FearlessGame> games = [.. _games];
                if (fearlessMatchDto.Index < games.Count)
                    games[fearlessMatchDto.Index] = game;
                else
                    games.Add(game);
                _games = games;
            }
            OnChange?.Invoke();
        }

        /// <summary>
        /// Delete a game of the series.
        /// </summary>
        /// <param name="index">Index of the game</param>
        public void DeleteGame(int index)
        {
            lock (_lock)
            {
                if (index < 0 || index >= _games.Count)
                    return;

                List<FearlessGame> games = [.. _games];
                games.RemoveAt(index);
                _games = games;
            }
            OnChange?.Invoke();
        }

        /// <summary>
        /// Delete all the games.
        /// </summary>
        public void Reset()
        {
            lock (_lock)
            {
                _games = [];
            }
            OnChange?.Invoke();
        }
    }
}
