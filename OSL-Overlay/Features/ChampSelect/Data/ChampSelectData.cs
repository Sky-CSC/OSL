namespace OSL_Overlay.Features.ChampSelect.Data
{
    /// <summary>
    /// What the League client says about the champion select (session): picks, bans and timers.
    /// The teams, the best of, the patch, the phase and the vs text are in their own services. No style, no image path. The views get a snapshot of it: they must not change it.
    /// </summary>
    public sealed class ChampSelectData
    {
        public ChampSelectTeamData Blue { get; set; } = ChampSelectTeamData.Create();
        public ChampSelectTeamData Red { get; set; } = ChampSelectTeamData.Create();

        /// <summary>Timer shown when no team is picking or banning.</summary>
        public ChampSelectTimerData CommonTimer { get; set; } = new();

        /// <summary>Who is picking or banning now.</summary>
        public ChampSelectTurnData Turn { get; set; } = new();

        /// <summary>
        /// Deep copy.
        /// </summary>
        public ChampSelectData Clone() => new()
        {
            Blue = Blue.Clone(),
            Red = Red.Clone(),
            CommonTimer = CommonTimer.Clone(),
            Turn = Turn.Clone()
        };
    }

    /// <summary>
    /// One team of the champion select: its picks, its bans and its timer.
    /// </summary>
    public sealed class ChampSelectTeamData
    {
        public ChampSelectTimerData Timer { get; set; } = new();
        public List<ChampSelectPickData> Picks { get; set; } = [];
        public List<ChampSelectBanData> Bans { get; set; } = [];

        /// <summary>
        /// Team with its empty picks and bans.
        /// </summary>
        public static ChampSelectTeamData Create(int nbPicks = 5, int nbBans = 5)
        {
            ChampSelectTeamData team = new();
            for (int i = 0; i < nbPicks; i++)
                team.Picks.Add(new());
            for (int i = 0; i < nbBans; i++)
                team.Bans.Add(new());
            return team;
        }

        /// <summary>
        /// Deep copy.
        /// </summary>
        public ChampSelectTeamData Clone() => new()
        {
            Timer = Timer.Clone(),
            Picks = [.. Picks.Select(pick => pick.Clone())],
            Bans = [.. Bans.Select(ban => ban.Clone())]
        };
    }

    /// <summary>
    /// A player and the champion he picks.
    /// </summary>
    public sealed class ChampSelectPickData
    {
        /// <summary>Champion picked, or hovered while picking (0 = none).</summary>
        public int ChampionId { get; set; }
        public bool IsPicking { get; set; }

        /// <summary>Name of the player in the League client (the overlay may show a custom name of the team instead).</summary>
        public string GameName { get; set; } = string.Empty;

        public string Spell1 { get; set; } = string.Empty;
        public string Spell2 { get; set; } = string.Empty;

        public ChampSelectPickData Clone() => (ChampSelectPickData)MemberwiseClone();
    }

    /// <summary>
    /// A ban.
    /// </summary>
    public sealed class ChampSelectBanData
    {
        /// <summary>Champion banned, or hovered while banning (0 = none).</summary>
        public int ChampionId { get; set; }
        public bool IsBanning { get; set; }
        public bool IsCompleted { get; set; }

        public ChampSelectBanData Clone() => (ChampSelectBanData)MemberwiseClone();
    }

    /// <summary>
    /// A timer: shown or not, and how long it lasts.
    /// </summary>
    public sealed class ChampSelectTimerData
    {
        public bool Show { get; set; }

        /// <summary>Duration in seconds.</summary>
        public int Duration { get; set; }

        public ChampSelectTimerData Clone() => (ChampSelectTimerData)MemberwiseClone();
    }

    /// <summary>
    /// Team that is acting.
    /// </summary>
    public enum ChampSelectTurnSide
    {
        None,
        Blue,
        Red
    }

    /// <summary>
    /// What the team that is acting does.
    /// </summary>
    public enum ChampSelectTurnKind
    {
        None,
        Pick,
        Ban
    }

    /// <summary>
    /// The pick or the ban in progress: which team, pick or ban, and its number for this team (1 to 5).
    /// Nothing is in progress between the phases and when the draft is over: Side and Kind are None.
    /// </summary>
    public sealed class ChampSelectTurnData
    {
        public ChampSelectTurnSide Side { get; set; }
        public ChampSelectTurnKind Kind { get; set; }

        /// <summary>Number of the pick or of the ban for the team that is acting (1 = its first pick or ban).</summary>
        public int Number { get; set; }

        public ChampSelectTurnData Clone() => (ChampSelectTurnData)MemberwiseClone();
    }
}
