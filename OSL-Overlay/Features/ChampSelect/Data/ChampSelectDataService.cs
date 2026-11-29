using Newtonsoft.Json;
using OSL_CDragon;
using OSL_Lcu.Schema.Lcu;
using OSL_Overlay.Infrastructure;

namespace OSL_Overlay.Features.ChampSelect.Data
{
    /// <summary>
    /// Champion select data: the session of the League client.
    /// It holds only data: the style is in the style store, the teams and the other information are in their own services,
    /// the images are found when they are drawn.
    /// </summary>
    public sealed class ChampSelectDataService : IChangeNotifier
    {
        /// <summary>Session used at the start, so the overlay is not empty before the first real session.</summary>
        private const string SampleSessionFile = "./DevData/ChampSelect/Session-2.json";

        private readonly CDragon _cdragon;
        private readonly object _lock = new();

        // Data being updated, only used under the lock. The views get a copy (Data), published after each change.
        private readonly ChampSelectData _working = new();
        private volatile ChampSelectData _data;

        /// <summary>
        /// Current data. It is a snapshot: it never changes, read it once per render.
        /// </summary>
        public ChampSelectData Data => _data;

        /// <inheritdoc />
        public event Action? OnChange;

        public ChampSelectDataService(CDragon cdragon)
        {
            _cdragon = cdragon;
            _data = _working.Clone();
            // Assets are downloaded in the background: the images drawn before are empty, so the views must render again.
            _cdragon.Updated += () => OnChange?.Invoke();

            if (File.Exists(SampleSessionFile))
            {
                string json = File.ReadAllText(SampleSessionFile);
                ChampSelectSession? session = JsonConvert.DeserializeObject<ChampSelectSession>(json);
                if (session != null)
                    ManageSession(session);
            }
        }

        /// <summary>Path of the splash image of a champion (empty when unknown or not downloaded yet).</summary>
        public string GetChampionSplash(int championId) => _cdragon.GetChampionSplash(championId);

        /// <summary>Path of the square image of a champion (empty when unknown or not downloaded yet).</summary>
        public string GetChampionSquare(int championId) => _cdragon.GetChampionSquare(championId);

        private void Publish()
        {
            lock (_lock)
            {
                _data = _working.Clone();
            }
            OnChange?.Invoke();
        }

        // ---------------------------------------------------------------------------------------------------------
        // Session of the League client
        // ---------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Update data from LCU session
        /// </summary>
        /// <param name="session"></param>
        public void ManageSession(ChampSelectSession session)
        {
            lock (_lock)
            {
                UpdatePlayerNames(session);
                UpdateChampionPick(session);
                UpdateChampionPickInProgress(session);
                UpdateChampionBans(session);
                UpdateChampionBansInProgress(session);
                // A ban completed in the actions is added to the session: bans are computed again to take it into account
                UpdateChampionBans(session);
                UpdateTurn(session);
                TimerPhase(session);
            }
            Publish();
        }

        private void UpdatePlayerNames(ChampSelectSession session)
        {
            foreach (var (player, index) in session.MyTeam.Select((value, idx) => (value, idx)))
            {
                _working.Blue.Picks[index].GameName = player.GameName;
            }

            foreach (var (player, index) in session.TheirTeam.Select((value, idx) => (value, idx)))
            {
                _working.Red.Picks[index].GameName = player.GameName;
            }
        }

        private void UpdateChampionPick(ChampSelectSession session)
        {
            foreach (var (player, index) in session.MyTeam.Select((value, idx) => (value, idx)))
            {
                _working.Blue.Picks[index].ChampionId = (int)player.ChampionId;
                _working.Blue.Picks[index].IsPicking = false;
            }

            foreach (var (player, index) in session.TheirTeam.Select((value, idx) => (value, idx)))
            {
                _working.Red.Picks[index].ChampionId = (int)player.ChampionId;
                _working.Red.Picks[index].IsPicking = false;
            }
        }

        private void UpdateChampionPickInProgress(ChampSelectSession session)
        {
            foreach (var contain in session.Actions)
            {
                foreach (var action in contain)
                {
                    if (action.Type == "pick" && action.IsInProgress)
                    {
                        if (action.IsAllyAction)
                        {
                            _working.Blue.Picks[(int)action.ActorCellId].ChampionId = action.ChampionId;
                            _working.Blue.Picks[(int)action.ActorCellId].IsPicking = true;
                            UpdateTimer("blue", 25);
                        }
                        else if (!action.IsAllyAction)
                        {
                            _working.Red.Picks[(int)action.ActorCellId - 5].ChampionId = action.ChampionId;
                            _working.Red.Picks[(int)action.ActorCellId - 5].IsPicking = true;
                            UpdateTimer("red", 25);
                        }
                    }
                }
            }
        }

        private void UpdateChampionBans(ChampSelectSession session)
        {
            int nbBlueBan = 0;
            foreach (var (ban, index) in session.Bans.MyTeamBans.Select((value, idx) => (value, idx)))
            {
                _working.Blue.Bans[index].ChampionId = ban;
                _working.Blue.Bans[index].IsCompleted = true;
                _working.Blue.Bans[index].IsBanning = false;
                nbBlueBan++;
            }
            for (int i = nbBlueBan; i < 5; i++)
            {
                _working.Blue.Bans[i].ChampionId = 0;
                _working.Blue.Bans[i].IsCompleted = false;
                _working.Blue.Bans[i].IsBanning = false;
            }

            int nbRedBan = 0;
            foreach (var (ban, index) in session.Bans.TheirTeamBans.Select((value, idx) => (value, idx)))
            {
                _working.Red.Bans[index].ChampionId = ban;
                _working.Red.Bans[index].IsCompleted = true;
                _working.Red.Bans[index].IsBanning = false;
                nbRedBan++;
            }
            for (int i = nbRedBan; i < 5; i++)
            {
                _working.Red.Bans[i].ChampionId = 0;
                _working.Red.Bans[i].IsCompleted = false;
                _working.Red.Bans[i].IsBanning = false;
            }
        }

        private void UpdateChampionBansInProgress(ChampSelectSession session)
        {
            foreach (var contain in session.Actions)
            {
                foreach (var action in contain)
                {
                    if (action.Type != "ban")
                        continue;

                    if (action.IsInProgress)
                    {
                        if (action.IsAllyAction) // 1 3 5 8 10
                        {
                            ChampSelectBanData ban = _working.Blue.Bans[BluePickTurn.GetValueOrDefault(action.PickTurn)];
                            ban.ChampionId = action.ChampionId;
                            ban.IsBanning = true;
                            UpdateTimer("blue", 25);
                        }
                        else // 2 4 6 7 9
                        {
                            ChampSelectBanData ban = _working.Red.Bans[RedPickTurn.GetValueOrDefault(action.PickTurn)];
                            ban.ChampionId = action.ChampionId;
                            ban.IsBanning = true;
                            UpdateTimer("red", 25);
                        }
                    }
                    else if (action.Completed)
                    {
                        if (action.IsAllyAction)
                        {
                            ChampSelectBanData ban = _working.Blue.Bans[BluePickTurn.GetValueOrDefault(action.PickTurn)];
                            ban.ChampionId = action.ChampionId;
                            ban.IsCompleted = true;
                            ban.IsBanning = false;
                            if (!session.Bans.MyTeamBans.Contains(action.ChampionId))
                                session.Bans.MyTeamBans.Add(action.ChampionId);
                        }
                        else
                        {
                            ChampSelectBanData ban = _working.Red.Bans[RedPickTurn.GetValueOrDefault(action.PickTurn)];
                            ban.ChampionId = action.ChampionId;
                            ban.IsCompleted = true;
                            ban.IsBanning = false;
                            if (!session.Bans.TheirTeamBans.Contains(action.ChampionId))
                                session.Bans.TheirTeamBans.Add(action.ChampionId);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Team that is picking or banning, and the number of its pick or of its ban.
        /// The number is found by counting the actions of the team in the order of the draft, because the pick turn
        /// of the actions is not always filled (e.g. custom games).
        /// </summary>
        private void UpdateTurn(ChampSelectSession session)
        {
            ChampSelectTurnData turn = _working.Turn;
            turn.Side = ChampSelectTurnSide.None;
            turn.Kind = ChampSelectTurnKind.None;
            turn.Number = 0;

            int blueBans = 0, redBans = 0, bluePicks = 0, redPicks = 0;
            foreach (var contain in session.Actions)
            {
                foreach (var action in contain)
                {
                    bool isBan = action.Type == "ban";
                    if (!isBan && action.Type != "pick")
                        continue; // phase transition

                    int number = action.IsAllyAction
                        ? (isBan ? ++blueBans : ++bluePicks)
                        : (isBan ? ++redBans : ++redPicks);

                    if (!action.IsInProgress)
                        continue;

                    turn.Side = action.IsAllyAction ? ChampSelectTurnSide.Blue : ChampSelectTurnSide.Red;
                    turn.Kind = isBan ? ChampSelectTurnKind.Ban : ChampSelectTurnKind.Pick;
                    turn.Number = number;
                    return;
                }
            }
        }

        /// <summary>Pick turn of the blue team to index of its ban.</summary>
        private static readonly Dictionary<int, int> BluePickTurn = new()
        {
            { 1, 0 },
            { 3, 1 },
            { 5, 2 },
            { 8, 3 },
            { 10, 4 }
        };

        /// <summary>Pick turn of the red team to index of its ban.</summary>
        private static readonly Dictionary<int, int> RedPickTurn = new()
        {
            { 2, 0 },
            { 4, 1 },
            { 6, 2 },
            { 7, 3 },
            { 9, 4 }
        };

        private void TimerPhase(ChampSelectSession session)
        {
            switch (session.Timer.Phase)
            {
                case "PLANNING":
                    UpdateTimer("common", 30);
                    break;
                case "BAN_PICK":
                    break;
                case "FINALIZATION":
                    UpdateTimer("common", 60);
                    break;
                case "GAME_STARTING":
                    UpdateTimer("common", 130);
                    break;
                default:
                    UpdateTimer("common", 0);
                    break;
            }
        }

        private void UpdateTimer(string side, int duration)
        {
            switch (side)
            {
                case "blue":
                    _working.Blue.Timer.Show = true;
                    _working.Red.Timer.Show = false;
                    _working.CommonTimer.Show = false;
                    _working.Blue.Timer.Duration = duration;
                    break;
                case "red":
                    _working.Red.Timer.Show = true;
                    _working.Blue.Timer.Show = false;
                    _working.CommonTimer.Show = false;
                    _working.Red.Timer.Duration = duration;
                    break;
                case "common":
                    _working.CommonTimer.Show = true;
                    _working.Blue.Timer.Show = false;
                    _working.Red.Timer.Show = false;
                    _working.CommonTimer.Duration = duration;
                    break;
                default:
                    _working.Blue.Timer.Show = false;
                    _working.Red.Timer.Show = false;
                    _working.CommonTimer.Show = false;
                    break;
            }
        }
    }
}
