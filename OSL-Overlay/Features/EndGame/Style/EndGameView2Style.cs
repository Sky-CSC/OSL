using OSL_Overlay.Infrastructure.Styles;
using OSL_Overlay.Shared.Models;

namespace OSL_Overlay.Features.EndGame.Style
{
    /// <summary>
    /// Style of the end of game view 2. It contains style only: colors, fonts, borders, icons of the decoration and the labels
    /// (the words that do not change with the game, like "Game Stats" or "Win"). No player, no champion, no team, no value of the game.
    /// The styles of the view 1 are used again where the view 2 shows the same thing (headband, texts of the statistics, bans, bars of the players, golds, event).
    /// </summary>
    public sealed class EndGameView2Style : IStyleCompletable
    {
        public string Background { get; set; } = string.Empty;
        public string Border { get; set; } = string.Empty;

        /// <summary>Top of the overlay: teams, result, kills and game time.</summary>
        public EndGameHeadbandStyle Headband { get; set; } = new();

        /// <summary>Kills of each team, next to the result.</summary>
        public EndGameKillsStyle Kills { get; set; } = new();

        /// <summary>Size of the boxes of the games won (their colors and borders are in the style of each team of the headband).</summary>
        public EndGameBoLayoutStyle BoGraphic { get; set; } = new();

        /// <summary>Banner under the headband: the event and the phase (the date is not shown).</summary>
        public EndGameEventStyle EventBanner { get; set; } = new();

        public EndGameView2GameStatsStyle GameStats { get; set; } = new();

        /// <summary>Damage (or any other statistic) of the players: the bars of the two teams face to face.</summary>
        public EndGameChampionStatsStyle ChampionStats { get; set; } = new();

        public EndGameGoldsStyle Golds { get; set; } = new();

        /// <summary>Band under the charts, for the logos of the event and of the sponsor.</summary>
        public EndGameLogosBandStyle LogosBand { get; set; } = new();

        /// <inheritdoc />
        public void Complete()
        {
            Background ??= string.Empty;
            Border ??= string.Empty;
            Headband ??= new();
            Kills ??= new();
            BoGraphic ??= new();
            EventBanner ??= new();
            GameStats ??= new();
            ChampionStats ??= new();
            Golds ??= new();
            LogosBand ??= new();

            Headband.Complete();
            Kills.Complete();
            BoGraphic.Complete();
            EventBanner.Complete();
            GameStats.Complete();
            ChampionStats.Complete();
            Golds.Complete();
            LogosBand.Complete();
        }
    }

    /// <summary>
    /// Font and color of the kills of each team.
    /// </summary>
    public sealed class EndGameKillsStyle
    {
        public Text BlueTeam { get; set; } = new();
        public Text RedTeam { get; set; } = new();

        public void Complete()
        {
            BlueTeam ??= new();
            RedTeam ??= new();
        }
    }

    /// <summary>
    /// Size of the boxes that show the games won of each team, in pixels.
    /// </summary>
    public sealed class EndGameBoLayoutStyle
    {
        /// <summary>Width of a box.</summary>
        public int SlotWidth { get; set; } = 70;

        /// <summary>Height of a box.</summary>
        public int SlotHeight { get; set; } = 25;

        /// <summary>Space between two boxes.</summary>
        public int Gap { get; set; } = 10;

        public void Complete()
        {
            // A file without these values (or with a wrong one) would make the boxes disappear
            if (SlotWidth <= 0) SlotWidth = 70;
            if (SlotHeight <= 0) SlotHeight = 25;
            if (Gap < 0) Gap = 10;
        }
    }

    /// <summary>
    /// The statistics of the left box.
    /// </summary>
    public sealed class EndGameView2GameStatsStyle
    {
        /// <summary>Background of the whole box.</summary>
        public string Background { get; set; } = string.Empty;

        /// <summary>Border of the whole box.</summary>
        public string Border { get; set; } = string.Empty;

        public Text Title { get; set; } = new();
        public EndGameStatTextStyle Kda { get; set; } = new();
        public EndGameStatTextStyle Golds { get; set; } = new();
        public EndGameStatTextStyle Towers { get; set; } = new();
        public EndGameDrakeStatStyle Drakes { get; set; } = new();
        public EndGameMonsterStatStyle Elders { get; set; } = new();
        public EndGameMonsterStatStyle Barons { get; set; } = new();
        public EndGameMonsterStatStyle Herald { get; set; } = new();
        public EndGameMonsterStatStyle VoidGrubs { get; set; } = new();
        public EndGameBansStyle Bans { get; set; } = new();

        public void Complete()
        {
            Background ??= string.Empty;
            Border ??= string.Empty;
            Title ??= new();
            Kda ??= new();
            Golds ??= new();
            Towers ??= new();
            Drakes ??= new();
            Elders ??= new();
            Barons ??= new();
            Herald ??= new();
            VoidGrubs ??= new();
            Bans ??= new();

            Kda.Complete();
            Golds.Complete();
            Towers.Complete();
            Drakes.Complete();
            Elders.Complete();
            Barons.Complete();
            Herald.Complete();
            VoidGrubs.Complete();
            Bans.Complete();
        }
    }

    /// <summary>
    /// An elite monster (elder dragon, baron, herald, void grubs), shown as a number or as icons for each team.
    /// </summary>
    public sealed class EndGameMonsterStatStyle
    {
        /// <summary>True: one icon for each monster killed. False: the number of monsters killed.</summary>
        public bool UseImage { get; set; } = false;

        public string Background { get; set; } = string.Empty;
        public string Border { get; set; } = string.Empty;

        /// <summary>Label of the statistic (e.g. "Barons").</summary>
        public Text Title { get; set; } = new();

        /// <summary>Font and color of the number of the blue team (when the icons are not used).</summary>
        public Text BlueValue { get; set; } = new();

        /// <summary>Font and color of the number of the red team (when the icons are not used).</summary>
        public Text RedValue { get; set; } = new();

        /// <summary>Icon repeated for each monster killed (the overlay uses the path).</summary>
        public Image Icon { get; set; } = new();

        public void Complete()
        {
            Background ??= string.Empty;
            Border ??= string.Empty;
            Title ??= new();
            BlueValue ??= new();
            RedValue ??= new();
            Icon ??= new();
        }
    }

    /// <summary>
    /// The dragons, shown as a number or as one icon for each dragon killed (there is an icon for each kind of dragon).
    /// </summary>
    public sealed class EndGameDrakeStatStyle
    {
        /// <summary>True: one icon for each dragon killed, in the order they were killed. False: the number of dragons killed.</summary>
        public bool UseImage { get; set; } = false;

        public string Background { get; set; } = string.Empty;
        public string Border { get; set; } = string.Empty;

        /// <summary>Label of the statistic (e.g. "Drakes").</summary>
        public Text Title { get; set; } = new();

        /// <summary>Font and color of the number of the blue team (when the icons are not used).</summary>
        public Text BlueValue { get; set; } = new();

        /// <summary>Font and color of the number of the red team (when the icons are not used).</summary>
        public Text RedValue { get; set; } = new();

        public EndGameDrakeIconsStyle Icons { get; set; } = new();

        public void Complete()
        {
            Background ??= string.Empty;
            Border ??= string.Empty;
            Title ??= new();
            BlueValue ??= new();
            RedValue ??= new();
            Icons ??= new();
            Icons.Complete();
        }
    }

    /// <summary>
    /// One icon for each kind of dragon (the overlay uses the path).
    /// </summary>
    public sealed class EndGameDrakeIconsStyle
    {
        public Image Air { get; set; } = new();
        public Image Chemtech { get; set; } = new();
        public Image Earth { get; set; } = new();
        public Image Fire { get; set; } = new();
        public Image Hextech { get; set; } = new();
        public Image Water { get; set; } = new();

        public void Complete()
        {
            Air ??= new();
            Chemtech ??= new();
            Earth ??= new();
            Fire ??= new();
            Hextech ??= new();
            Water ??= new();
        }
    }

    /// <summary>
    /// Band at the bottom right, left empty to hold the logos (put them in the background image).
    /// </summary>
    public sealed class EndGameLogosBandStyle
    {
        /// <summary>When false the band is not shown and the two boxes above it are made higher.</summary>
        public bool Show { get; set; } = true;

        public string Background { get; set; } = string.Empty;
        public string Border { get; set; } = string.Empty;

        public void Complete()
        {
            Background ??= string.Empty;
            Border ??= string.Empty;
        }
    }
}
