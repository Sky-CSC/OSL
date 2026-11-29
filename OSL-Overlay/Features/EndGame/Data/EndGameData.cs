namespace OSL_Overlay.Features.EndGame.Data
{
    /// <summary>
    /// What is known about the game that just ended: the match and its timeline (from OSL-Server).
    /// The teams, the best of and the phase are in their own services. No style, no image path. The views get a snapshot of it: they must not change it.
    /// </summary>
    public sealed class EndGameData
    {
        /// <summary>Duration of the game, as mm:ss.</summary>
        public string Timer { get; set; } = string.Empty;

        public EndGameTeamData Blue { get; set; } = new();
        public EndGameTeamData Red { get; set; } = new();

        public EndGameStatData Kda { get; set; } = new();
        public EndGameStatData Golds { get; set; } = new();
        public EndGameStatData Towers { get; set; } = new();

        public EndGameCountData VoidGrubs { get; set; } = new();
        public EndGameCountData Herald { get; set; } = new();
        public EndGameCountData Atakhan { get; set; } = new();
        public EndGameCountData Elders { get; set; } = new();
        public EndGameCountData Barons { get; set; } = new();

        /// <summary>Gold difference of each frame of the game, and the elite monsters killed. The latest first.</summary>
        public List<EndGameEventData> Events { get; set; } = [];

        /// <summary>Champions banned by the blue team.</summary>
        public List<int> BlueBans { get; set; } = [0, 0, 0, 0, 0];

        /// <summary>Champions banned by the red team.</summary>
        public List<int> RedBans { get; set; } = [0, 0, 0, 0, 0];

        /// <summary>Title of the statistic shown for each player (e.g. "Damage Dealt To Champions").</summary>
        public string StatisticTitle { get; set; } = string.Empty;

        public List<EndGamePlayerData> BluePlayers { get; set; } = EmptyPlayers();
        public List<EndGamePlayerData> RedPlayers { get; set; } = EmptyPlayers();

        private static List<EndGamePlayerData> EmptyPlayers() => [new(), new(), new(), new(), new()];

        /// <summary>
        /// Deep copy.
        /// </summary>
        public EndGameData Clone() => new()
        {
            Timer = Timer,
            Blue = Blue.Clone(),
            Red = Red.Clone(),
            Kda = Kda.Clone(),
            Golds = Golds.Clone(),
            Towers = Towers.Clone(),
            VoidGrubs = VoidGrubs.Clone(),
            Herald = Herald.Clone(),
            Atakhan = Atakhan.Clone(),
            Elders = Elders.Clone(),
            Barons = Barons.Clone(),
            Events = [.. Events.Select(e => e.Clone())],
            BlueBans = [.. BlueBans],
            RedBans = [.. RedBans],
            StatisticTitle = StatisticTitle,
            BluePlayers = [.. BluePlayers.Select(p => p.Clone())],
            RedPlayers = [.. RedPlayers.Select(p => p.Clone())]
        };
    }

    /// <summary>
    /// A team: its result in the match.
    /// </summary>
    public sealed class EndGameTeamData
    {
        public bool Win { get; set; }

        public EndGameTeamData Clone() => (EndGameTeamData)MemberwiseClone();
    }

    /// <summary>
    /// A statistic with a value for each team, ready to be shown (e.g. "53,6K").
    /// </summary>
    public sealed class EndGameStatData
    {
        public string Blue { get; set; } = string.Empty;
        public string Red { get; set; } = string.Empty;

        public EndGameStatData Clone() => (EndGameStatData)MemberwiseClone();
    }

    /// <summary>
    /// A number for each team (e.g. the barons killed).
    /// </summary>
    public sealed class EndGameCountData
    {
        public int Blue { get; set; }
        public int Red { get; set; }

        public EndGameCountData Clone() => (EndGameCountData)MemberwiseClone();
    }

    /// <summary>
    /// An event of the game: a gold difference or an elite monster killed.
    /// </summary>
    public sealed class EndGameEventData
    {
        /// <summary>"Gold", or the type of the monster (e.g. "AIR_DRAGON", "BARON_NASHOR").</summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>Team of the event: 100 blue, 200 red (0 for a gold difference).</summary>
        public int TeamId { get; set; } = 100;

        /// <summary>Time of the event in the game, in milliseconds.</summary>
        public long Timestamp { get; set; }

        /// <summary>Gold difference (positive = blue ahead) for a "Gold" event.</summary>
        public int Value { get; set; }

        public EndGameEventData Clone() => (EndGameEventData)MemberwiseClone();
    }

    /// <summary>
    /// A player and the statistic shown for him.
    /// </summary>
    public sealed class EndGamePlayerData
    {
        public int ChampionId { get; set; }
        public string Name { get; set; } = string.Empty;

        /// <summary>Raw value of the statistic (the bar is computed from it).</summary>
        public string Stat { get; set; } = string.Empty;

        public EndGamePlayerData Clone() => (EndGamePlayerData)MemberwiseClone();
    }
}
