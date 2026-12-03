using Newtonsoft.Json;
using OSL_CDragon;
using OSL_Overlay.Features.GameHistory.Data;
using OSL_Overlay.Infrastructure;
using OSL_Overlay.Infrastructure.Server;
using OSL_Overlay.Shared.Models;
using OSL_RGDP.Schema.Riot;
using OSL_Utils.WebSocket;
using System.Reflection;
using System.Text.RegularExpressions;

namespace OSL_Overlay.Features.EndGame.Data
{
    /// <summary>
    /// End of game data: the match and the timeline of OSL-Server.
    /// It holds only data: the style is in the style store, the teams and the other information are in their own services,
    /// the images are found when they are drawn.
    /// </summary>
    public sealed class EndGameDataService : IChangeNotifier
    {
        /// <summary>Files used at the start, so the overlay is not empty before the first real match.</summary>
        private const string SampleMatchFile = "./DevData/EndGame/MatchDto.json";
        private const string SampleTimelineFile = "./DevData/EndGame/TimelineDto.json";
        private const string DefaultStatistic = "TotalDamageDealtToChampions";

        private readonly WebSocketClient _client;
        private readonly CDragon _cdragon;
        private readonly GameHistoryService _history;
        private readonly object _lock = new();
        private readonly Dictionary<string, PropertyInfo> _propertyCache = new();

        // Data being updated, only used under the lock. The views get a copy (Data), published after each change.
        private readonly EndGameData _working = new();
        private volatile EndGameData _data;

        private MatchDto _matchDto = new();
        private TimelineDto _timelineDto = new();
        private string _lastStatistic = DefaultStatistic;

        /// <summary>
        /// Current data. It is a snapshot: it never changes, read it once per render.
        /// </summary>
        public EndGameData Data => _data;

        /// <summary>
        /// Statistics of a player that can be shown (the numbers of the match).
        /// </summary>
        public List<string> ParticipantProperties { get; private set; } = [];

        /// <inheritdoc />
        public event Action? OnChange;

        public EndGameDataService(WebSocketClient client, CDragon cdragon, GameHistoryService history)
        {
            _client = client;
            _cdragon = cdragon;
            _history = history;
            _data = _working.Clone();
            // Assets are downloaded in the background: the images drawn before are empty, so the views must render again.
            _cdragon.Updated += () => OnChange?.Invoke();
            LoadParticipantProperties();

            MatchDto? matchDto = null;
            TimelineDto? timelineDto = null;
            if (File.Exists(SampleMatchFile))
                matchDto = JsonConvert.DeserializeObject<MatchDto>(File.ReadAllText(SampleMatchFile));
            if (File.Exists(SampleTimelineFile))
                timelineDto = JsonConvert.DeserializeObject<TimelineDto>(File.ReadAllText(SampleTimelineFile));

            if (matchDto != null)
                SetMatch(matchDto);
            if (timelineDto != null)
                SetTimeline(timelineDto);
        }

        /// <summary>Path of the square image of a champion (empty when unknown or not downloaded yet).</summary>
        public string GetChampionSquare(int championId) => _cdragon.GetChampionSquare(championId);

        /// <summary>Path of the tile image of a champion (empty when unknown or not downloaded yet).</summary>
        public string GetChampionTile(int championId) => _cdragon.GetChampionTile(championId);

        private void Publish()
        {
            lock (_lock)
            {
                _data = _working.Clone();
            }
            OnChange?.Invoke();
        }

        // ---------------------------------------------------------------------------------------------------------
        // Match and timeline of OSL-Server
        // ---------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Set the match of the end of game
        /// </summary>
        public void SetMatch(MatchDto matchDto)
        {
            lock (_lock)
            {
                _matchDto = matchDto;
                UpdateTimer();
                UpdateWin();
                UpdateParticipantsStats();
                UpdateBans();
                UpdateTotalInfo(DefaultStatistic, publish: false);
            }
            Publish();
        }

        /// <summary>
        /// Set the timeline of the end of game
        /// </summary>
        public void SetTimeline(TimelineDto timelineDto)
        {
            lock (_lock)
            {
                _timelineDto = timelineDto;
                UpdateGolds();
                UpdateEliteMonsterStats();
                _working.Events = [.. _working.Events.OrderByDescending(e => e.Timestamp)];
            }
            Publish();
        }

        private void UpdateTimer()
        {
            if (_matchDto.Info.GameDuration != 0)
                _working.Timer = TimeSpan.FromSeconds(_matchDto.Info.GameDuration).ToString(@"mm\:ss");
            else
                _working.Timer = "00:00";
        }

        private void UpdateWin()
        {
            foreach (var team in _matchDto.Info.Teams)
            {
                if (team.TeamId == 100)
                    _working.Blue.Win = team.Win;
                else
                    _working.Red.Win = team.Win;
            }
        }

        private void UpdateParticipantsStats()
        {
            var selectors = new Dictionary<string, Func<ParticipantDto, int>>
            {
                ["Kills"] = p => p.Kills,
                ["Deaths"] = p => p.Deaths,
                ["Assists"] = p => p.Assists,
                ["Golds"] = p => p.GoldEarned,
                ["Towers"] = p => p.TurretKills
            };

            var blueTotals = selectors.ToDictionary(x => x.Key, x => 0);
            var redTotals = selectors.ToDictionary(x => x.Key, x => 0);

            foreach (var player in _matchDto.Info.Participants)
            {
                foreach (var (key, selector) in selectors)
                {
                    int value = selector(player);
                    if (player.TeamId == 100)
                        blueTotals[key] += value;
                    else
                        redTotals[key] += value;
                }
            }

            string Blue(string key) => StatFormat.Format(blueTotals[key].ToString());
            string Red(string key) => StatFormat.Format(redTotals[key].ToString());

            _working.Golds = new EndGameStatData { Blue = Blue("Golds"), Red = Red("Golds") };
            _working.Towers = new EndGameStatData { Blue = Blue("Towers"), Red = Red("Towers") };
            _working.Kda = new EndGameStatData
            {
                Blue = $"{Blue("Kills")}/{Blue("Deaths")}/{Blue("Assists")}",
                Red = $"{Red("Kills")}/{Red("Deaths")}/{Red("Assists")}"
            };
        }

        private void UpdateBans()
        {
            List<int> blue = [];
            List<int> red = [];
            foreach (var team in _matchDto.Info.Teams)
            {
                foreach (var ban in team.Bans)
                {
                    if (team.TeamId == 100)
                        blue.Add(ban.ChampionId);
                    else
                        red.Add(ban.ChampionId);
                }
            }
            _working.BlueBans = blue;
            _working.RedBans = red;
        }

        private void UpdateGolds()
        {
            List<EndGameEventData> events = [];
            foreach (var frame in _timelineDto.Info.Frames)
            {
                int blueGolds = 0;
                int redGolds = 0;
                blueGolds += frame.ParticipantFrames.Participant1.TotalGold;
                blueGolds += frame.ParticipantFrames.Participant2.TotalGold;
                blueGolds += frame.ParticipantFrames.Participant3.TotalGold;
                blueGolds += frame.ParticipantFrames.Participant4.TotalGold;
                blueGolds += frame.ParticipantFrames.Participant5.TotalGold;

                redGolds += frame.ParticipantFrames.Participant6.TotalGold;
                redGolds += frame.ParticipantFrames.Participant7.TotalGold;
                redGolds += frame.ParticipantFrames.Participant8.TotalGold;
                redGolds += frame.ParticipantFrames.Participant9.TotalGold;
                redGolds += frame.ParticipantFrames.Participant10.TotalGold;

                events.Add(new EndGameEventData { Type = "Gold", TeamId = 0, Timestamp = frame.Timestamp, Value = blueGolds - redGolds });
            }
            _working.Events = events;
        }

        /// <summary>Elite monsters whose kills are kept as events (the 5 counted ones and the 6 kinds of dragon).</summary>
        private static readonly HashSet<string> EliteMonsters =
        [
            "HORDE", "RIFTHERALD", "ATAKHAN", "ELDER_DRAGON", "BARON_NASHOR",
            "AIR_DRAGON", "CHEMTECH_DRAGON", "EARTH_DRAGON", "FIRE_DRAGON", "HEXTECH_DRAGON", "WATER_DRAGON"
        ];

        private void UpdateEliteMonsterStats()
        {
            var blueMonsters = EliteMonsters.ToDictionary(key => key, key => 0);
            var redMonsters = EliteMonsters.ToDictionary(key => key, key => 0);

            foreach (var frame in _timelineDto.Info.Frames)
            {
                foreach (var ev in frame.Events)
                {
                    if (ev.Type != "ELITE_MONSTER_KILL") continue;

                    string key = ev.MonsterType;
                    if (ev.MonsterType == "DRAGON")
                        key = ev.MonsterSubType;

                    if (EliteMonsters.Contains(key))
                    {
                        if (ev.KillerTeamId == 100)
                            blueMonsters[key]++;
                        else
                            redMonsters[key]++;

                        _working.Events.Add(new EndGameEventData { Type = key, TeamId = ev.KillerTeamId, Timestamp = ev.Timestamp });
                    }
                }
            }

            _working.VoidGrubs = new EndGameCountData { Blue = blueMonsters["HORDE"], Red = redMonsters["HORDE"] };
            _working.Herald = new EndGameCountData { Blue = blueMonsters["RIFTHERALD"], Red = redMonsters["RIFTHERALD"] };
            _working.Atakhan = new EndGameCountData { Blue = blueMonsters["ATAKHAN"], Red = redMonsters["ATAKHAN"] };
            _working.Elders = new EndGameCountData { Blue = blueMonsters["ELDER_DRAGON"], Red = redMonsters["ELDER_DRAGON"] };
            _working.Barons = new EndGameCountData { Blue = blueMonsters["BARON_NASHOR"], Red = redMonsters["BARON_NASHOR"] };
        }

        // ---------------------------------------------------------------------------------------------------------
        // Statistic of the players
        // ---------------------------------------------------------------------------------------------------------

        private void LoadParticipantProperties()
        {
            ParticipantProperties = typeof(ParticipantDto)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p =>
                {
                    var t = p.PropertyType;
                    return t == typeof(int) || t == typeof(double);
                })
                .Select(p =>
                {
                    var attr = p.GetCustomAttribute<JsonPropertyAttribute>();
                    return attr?.PropertyName ?? p.Name;
                })
                .OrderBy(p => p)
                .ToList();
        }

        /// <summary>
        /// Choose the statistic shown for each player.
        /// </summary>
        /// <param name="propertyName">Name of the statistic (one of <see cref="ParticipantProperties"/>)</param>
        public void UpdateTotalInfo(string propertyName)
        {
            UpdateTotalInfo(propertyName, publish: true);
        }

        private void UpdateTotalInfo(string propertyName, bool publish)
        {
            if (_matchDto?.Info?.Participants == null || !_matchDto.Info.Participants.Any())
                return;

            lock (_lock)
            {
                _lastStatistic = propertyName;
                _working.StatisticTitle = ToTitleCase(propertyName);

                List<EndGamePlayerData> blue = [];
                List<EndGamePlayerData> red = [];
                foreach (var player in _matchDto.Info.Participants)
                {
                    EndGamePlayerData data = new()
                    {
                        ChampionId = player.ChampionId,
                        Name = player.RiotIdGameName,
                        Stat = GetPlayerStatValue(player, propertyName)?.ToString() ?? "0"
                    };
                    if (player.TeamId == 100)
                        blue.Add(data);
                    else
                        red.Add(data);
                }
                _working.BluePlayers = blue;
                _working.RedPlayers = red;
            }

            if (publish)
                Publish();
        }

        private object? GetPlayerStatValue(ParticipantDto player, string propertyName)
        {
            if (player == null || string.IsNullOrWhiteSpace(propertyName))
                return null;

            if (!_propertyCache.TryGetValue(propertyName.ToLowerInvariant(), out var prop))
            {
                prop = typeof(ParticipantDto)
                    .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .FirstOrDefault(p =>
                    {
                        var attr = p.GetCustomAttribute<JsonPropertyAttribute>();
                        return string.Equals(p.Name, propertyName, StringComparison.OrdinalIgnoreCase)
                            || (attr != null && string.Equals(attr.PropertyName, propertyName, StringComparison.OrdinalIgnoreCase));
                    });

                if (prop != null)
                    _propertyCache[propertyName.ToLowerInvariant()] = prop;
            }

            return prop?.GetValue(player);
        }

        private static string ToTitleCase(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            input = Regex.Replace(input.Trim(), @"^Total", "", RegexOptions.IgnoreCase);

            var text = Regex.Replace(input, "([a-z])([A-Z])", "$1 $2");
            text = text.Replace("_", " ").Replace("-", " ");
            return char.ToUpper(text[0]) + text[1..];
        }

        // ---------------------------------------------------------------------------------------------------------
        // Requests to OSL-Server
        // ---------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Ask OSL-Server for a match
        /// </summary>
        public async Task CustomSetMatch(long matchDtoId)
        {
            // The id entered by hand is kept even if OSL-Server does not answer
            _history.Record(matchDtoId, GameHistorySource.Manual);
            await _client.SendAsync(MessageTypes.EndGameMatch, matchDtoId);
        }

        /// <summary>
        /// Ask OSL-Server for the timeline of a match
        /// </summary>
        public async Task CustomSetTimeline(long timelineDtoId)
        {
            await _client.SendAsync(MessageTypes.EndGameTimeline, timelineDtoId);
        }
    }
}
