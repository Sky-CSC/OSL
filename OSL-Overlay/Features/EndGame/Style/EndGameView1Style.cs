using OSL_Overlay.Shared.Models;
using OSL_Overlay.Infrastructure.Styles;

namespace OSL_Overlay.Features.EndGame.Style
{
    /// <summary>
    /// Style of the end of game view 1. It contains style only: colors, fonts, borders, icons of the decoration and the labels
    /// (the words that do not change with the game, like "Game Stats" or "Win"). No player, no champion, no team, no value of the game.
    /// The names are the same as in the style files written before, so these files can still be read.
    /// The texts are <see cref="Text"/> objects because the Customize page edits them directly; the overlay uses only the attributes that page can change.
    /// </summary>
    public sealed class EndGameView1Style : IStyleCompletable
    {
        /// <summary>Number of players and of bans of a team.</summary>
        public const int SlotsPerTeam = 5;

        public string Background { get; set; } = string.Empty;
        public string Border { get; set; } = string.Empty;
        public string StatsBackground { get; set; } = string.Empty;
        public string StatsBorder { get; set; } = string.Empty;
        public EndGameHeadbandStyle TimerTeamsHeadband { get; set; } = new();
        public EndGameGameStatsStyle GameStats { get; set; } = new();
        public EndGameChampionStatsStyle ChampionStats { get; set; } = new();
        public EndGameBansStyle Bans { get; set; } = new();
        public EndGameGoldsStyle Golds { get; set; } = new();
        public EndGameEventStyle EventInfo { get; set; } = new();

        /// <inheritdoc />
        public void Complete()
        {
            Background ??= string.Empty;
            Border ??= string.Empty;
            StatsBackground ??= string.Empty;
            StatsBorder ??= string.Empty;
            TimerTeamsHeadband ??= new();
            GameStats ??= new();
            ChampionStats ??= new();
            Bans ??= new();
            Golds ??= new();
            EventInfo ??= new();

            TimerTeamsHeadband.Complete();
            GameStats.Complete();
            ChampionStats.Complete();
            Bans.Complete();
            Golds.Complete();
            EventInfo.Complete();
        }
    }

    // ---------------------------------------------------------------------------------------------------------
    // Headband: teams, result and time
    // ---------------------------------------------------------------------------------------------------------

    public sealed class EndGameHeadbandStyle
    {
        public string Background { get; set; } = string.Empty;
        public string Border { get; set; } = string.Empty;

        /// <summary>Label of the game time (e.g. "Game Timer").</summary>
        public Text Title { get; set; } = new();

        /// <summary>Font and color of the game time.</summary>
        public Text Timer { get; set; } = new();

        /// <summary>Label shown for the winner (e.g. "Win").</summary>
        public Text WinText { get; set; } = new();

        /// <summary>Label shown for the loser (e.g. "Loss").</summary>
        public Text LossText { get; set; } = new();

        public EndGameTeamStyle BlueTeam { get; set; } = new();
        public EndGameTeamStyle RedTeam { get; set; } = new();

        public void Complete()
        {
            Background ??= string.Empty;
            Border ??= string.Empty;
            Title ??= new();
            Timer ??= new();
            WinText ??= new();
            LossText ??= new();
            BlueTeam ??= new();
            RedTeam ??= new();
            BlueTeam.Complete();
            RedTeam.Complete();
        }
    }

    public sealed class EndGameTeamStyle
    {
        /// <summary>Css class of the side ("blue-side" or "red-side").</summary>
        public string Side { get; set; } = string.Empty;
        public bool ShowLogo { get; set; } = true;
        public bool ShowName { get; set; } = false;
        public bool ShowTag { get; set; } = true;

        /// <summary>Font and color of the name of the team.</summary>
        public Text Name { get; set; } = new();

        /// <summary>Font and color of the tag of the team.</summary>
        public Text Tag { get; set; } = new();

        public EndGameBoStyle BoGraphic { get; set; } = new();

        public void Complete()
        {
            Side ??= string.Empty;
            Name ??= new();
            Tag ??= new();
            BoGraphic ??= new();
            BoGraphic.Complete();
        }
    }

    public sealed class EndGameBoStyle
    {
        public bool Show { get; set; } = false;

        /// <summary>Box of a game won (the overlay uses the background and the border).</summary>
        public Text Win { get; set; } = new();

        /// <summary>Box of a game not played (the overlay uses the background and the border).</summary>
        public Text Undef { get; set; } = new();

        public void Complete()
        {
            Win ??= new();
            Undef ??= new();
        }
    }

    // ---------------------------------------------------------------------------------------------------------
    // Game stats: kda, golds, towers and elite monsters
    // ---------------------------------------------------------------------------------------------------------

    public sealed class EndGameGameStatsStyle
    {
        public string Background { get; set; } = string.Empty;
        public string Border { get; set; } = string.Empty;
        public Text Title { get; set; } = new();
        public EndGameStatTextStyle Kda { get; set; } = new();
        public EndGameStatTextStyle Golds { get; set; } = new();
        public EndGameStatTextStyle Towers { get; set; } = new();
        public EndGameStatImageStyle VoidGrubs { get; set; } = new();
        public EndGameStatImageStyle Herald { get; set; } = new();
        public EndGameStatImageStyle Atakhan { get; set; } = new();
        public EndGameDrakeStyle Drakes { get; set; } = new();
        public EndGameStatImageStyle Elders { get; set; } = new();
        public EndGameStatImageStyle Barons { get; set; } = new();

        public void Complete()
        {
            Background ??= string.Empty;
            Border ??= string.Empty;
            Title ??= new();
            Kda ??= new();
            Golds ??= new();
            Towers ??= new();
            VoidGrubs ??= new();
            Herald ??= new();
            Atakhan ??= new();
            Drakes ??= new();
            Elders ??= new();
            Barons ??= new();

            Kda.Complete();
            Golds.Complete();
            Towers.Complete();
            VoidGrubs.Complete();
            Herald.Complete();
            Atakhan.Complete();
            Drakes.Complete();
            Elders.Complete();
            Barons.Complete();
        }
    }

    /// <summary>
    /// A statistic shown as a text for each team (kda, golds, towers).
    /// </summary>
    public sealed class EndGameStatTextStyle
    {
        public string Background { get; set; } = string.Empty;
        public string Border { get; set; } = string.Empty;

        /// <summary>Label of the statistic (e.g. "KDA").</summary>
        public Text Title { get; set; } = new();

        /// <summary>Font and color of the value of the blue team.</summary>
        public Text BlueTeam { get; set; } = new();

        /// <summary>Font and color of the value of the red team.</summary>
        public Text RedTeam { get; set; } = new();

        public void Complete()
        {
            Background ??= string.Empty;
            Border ??= string.Empty;
            Title ??= new();
            BlueTeam ??= new();
            RedTeam ??= new();
        }
    }

    /// <summary>
    /// A statistic shown as a number of icons for each team (void grubs, herald, elders, barons).
    /// </summary>
    public sealed class EndGameStatImageStyle
    {
        public string Background { get; set; } = string.Empty;
        public string Border { get; set; } = string.Empty;

        /// <summary>Label of the statistic (e.g. "Heralds").</summary>
        public Text Title { get; set; } = new();

        /// <summary>Icon repeated for each monster killed (the overlay uses the path).</summary>
        public Image Image { get; set; } = new();

        public void Complete()
        {
            Background ??= string.Empty;
            Border ??= string.Empty;
            Title ??= new();
            Image ??= new();
        }
    }

    /// <summary>
    /// The dragons: one icon for each kind of dragon.
    /// </summary>
    public sealed class EndGameDrakeStyle
    {
        public string Background { get; set; } = string.Empty;
        public string Border { get; set; } = string.Empty;
        public Text Title { get; set; } = new();
        public EndGameStatImageStyle Air { get; set; } = new();
        public EndGameStatImageStyle Chemtech { get; set; } = new();
        public EndGameStatImageStyle Earth { get; set; } = new();
        public EndGameStatImageStyle Fire { get; set; } = new();
        public EndGameStatImageStyle Hextech { get; set; } = new();
        public EndGameStatImageStyle Water { get; set; } = new();

        public void Complete()
        {
            Background ??= string.Empty;
            Border ??= string.Empty;
            Title ??= new();
            Air ??= new();
            Chemtech ??= new();
            Earth ??= new();
            Fire ??= new();
            Hextech ??= new();
            Water ??= new();
            Air.Complete();
            Chemtech.Complete();
            Earth.Complete();
            Fire.Complete();
            Hextech.Complete();
            Water.Complete();
        }
    }

    // ---------------------------------------------------------------------------------------------------------
    // Champion stats
    // ---------------------------------------------------------------------------------------------------------

    public sealed class EndGameChampionStatsStyle
    {
        public string Background { get; set; } = string.Empty;
        public string Border { get; set; } = string.Empty;

        /// <summary>Font and color of the title (the words are the statistic chosen).</summary>
        public Text Title { get; set; } = new();

        public List<EndGamePlayerStyle> BlueTeam { get; set; } = [];
        public List<EndGamePlayerStyle> RedTeam { get; set; } = [];

        public void Complete()
        {
            Background ??= string.Empty;
            Border ??= string.Empty;
            Title ??= new();
            BlueTeam = CompleteTeam(BlueTeam);
            RedTeam = CompleteTeam(RedTeam);
        }

        private static List<EndGamePlayerStyle> CompleteTeam(List<EndGamePlayerStyle>? team)
        {
            team ??= [];
            team.RemoveAll(player => player is null);
            foreach (var player in team)
                player.Complete();
            while (team.Count < EndGameView1Style.SlotsPerTeam)
                team.Add(new());
            return team;
        }
    }

    public sealed class EndGamePlayerStyle
    {
        public EndGameChampionImageStyle Image { get; set; } = new();

        /// <summary>Font and color of the name of the player.</summary>
        public Text Name { get; set; } = new();

        /// <summary>Font and color of the value of the statistic.</summary>
        public Text Stat { get; set; } = new();

        /// <summary>Bar under the value (its size is computed from the value).</summary>
        public EndGameBarStyle Bar { get; set; } = new();

        public void Complete()
        {
            Image ??= new();
            Name ??= new();
            Stat ??= new();
            Bar ??= new();
        }
    }

    public sealed class EndGameChampionImageStyle
    {
        public string Border { get; set; } = string.Empty;
    }

    public sealed class EndGameBarStyle
    {
        public string Background { get; set; } = string.Empty;
        public string Border { get; set; } = string.Empty;
    }

    // ---------------------------------------------------------------------------------------------------------
    // Bans, golds and event
    // ---------------------------------------------------------------------------------------------------------

    public sealed class EndGameBansStyle
    {
        public string Background { get; set; } = string.Empty;
        public string Border { get; set; } = string.Empty;
        public Text Title { get; set; } = new();
        public List<EndGameBanStyle> BlueTeam { get; set; } = [];
        public List<EndGameBanStyle> RedTeam { get; set; } = [];

        public void Complete()
        {
            Background ??= string.Empty;
            Border ??= string.Empty;
            Title ??= new();
            BlueTeam = CompleteTeam(BlueTeam);
            RedTeam = CompleteTeam(RedTeam);
        }

        private static List<EndGameBanStyle> CompleteTeam(List<EndGameBanStyle>? team)
        {
            team ??= [];
            team.RemoveAll(ban => ban is null);
            while (team.Count < EndGameView1Style.SlotsPerTeam)
                team.Add(new());
            return team;
        }
    }

    public sealed class EndGameBanStyle
    {
        public string Border { get; set; } = string.Empty;
    }

    public sealed class EndGameGoldsStyle
    {
        public string Background { get; set; } = string.Empty;
        public string Border { get; set; } = string.Empty;
        public Text Title { get; set; } = new();
        public string BlueGoldsColor { get; set; } = string.Empty;

        /// <summary>Font and color of the numbers when the blue team is ahead.</summary>
        public Text BlueText { get; set; } = new();
        public string RedGoldsColor { get; set; } = string.Empty;

        /// <summary>Font and color of the numbers when the red team is ahead.</summary>
        public Text RedText { get; set; } = new();
        public string CommonGoldsColor { get; set; } = string.Empty;

        /// <summary>Font and color of the numbers when the teams are even.</summary>
        public Text CommonText { get; set; } = new();
        public string GoldLinkColor { get; set; } = string.Empty;
        public string BackgroundChartColor { get; set; } = string.Empty;

        public void Complete()
        {
            Background ??= string.Empty;
            Border ??= string.Empty;
            Title ??= new();
            BlueGoldsColor ??= string.Empty;
            BlueText ??= new();
            RedGoldsColor ??= string.Empty;
            RedText ??= new();
            CommonGoldsColor ??= string.Empty;
            CommonText ??= new();
            GoldLinkColor ??= string.Empty;
            BackgroundChartColor ??= string.Empty;
        }
    }

    /// <summary>
    /// Footer with the event, the phase and the date: the style of their texts (the words come from the phase data).
    /// </summary>
    public sealed class EndGameEventStyle
    {
        public string Background { get; set; } = string.Empty;
        public string Border { get; set; } = string.Empty;
        public Text Event { get; set; } = new();
        public Text Phase { get; set; } = new();
        public Text Date { get; set; } = new();

        public void Complete()
        {
            Background ??= string.Empty;
            Border ??= string.Empty;
            Event ??= new();
            Phase ??= new();
            Date ??= new();
        }
    }
}
