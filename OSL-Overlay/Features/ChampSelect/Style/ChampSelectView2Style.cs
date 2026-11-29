using OSL_Overlay.Infrastructure.Styles;
using OSL_Overlay.Shared.Models;

namespace OSL_Overlay.Features.ChampSelect.Style
{
    /// <summary>
    /// Style of the champion select view 2. It contains style only (colors, fonts, borders, images of the decoration, what is shown or hidden):
    /// no player, no champion, no team. The style of a team, of a pick, of a ban, of the coach, of the timer, of the best of and of the patch
    /// is the one of the view 1, so the same components draw them.
    /// </summary>
    public sealed class ChampSelectView2Style : IStyleCompletable
    {
        public string Background { get; set; } = string.Empty;

        /// <summary>Background behind the coach and the bans of a team.</summary>
        public string TopBackground { get; set; } = string.Empty;

        /// <summary>Background of the block between the two teams.</summary>
        public string CenterBackground { get; set; } = string.Empty;

        public ChampSelectTeamStyle BlueTeam { get; set; } = new();
        public ChampSelectTeamStyle RedTeam { get; set; } = new();
        public ChampSelectPatchStyle Patch { get; set; } = new();
        public ChampSelectTimerStyle CommonTimer { get; set; } = new();
        public ChampSelectPhaseStyle PhaseInfo { get; set; } = new();

        /// <summary>Logo of the event, between the logos of the two teams.</summary>
        public Image EventLogo { get; set; } = new();

        /// <summary>Text that tells who is picking or banning (e.g. "Red side" and "2nd pick").</summary>
        public ChampSelectTurnStyle Turn { get; set; } = new();

        /// <summary>Effect of a pick that is locked in.</summary>
        public ChampSelectExpandStyle Expand { get; set; } = new();

        /// <inheritdoc />
        public void Complete()
        {
            Background ??= string.Empty;
            TopBackground ??= string.Empty;
            CenterBackground ??= string.Empty;
            BlueTeam ??= new();
            RedTeam ??= new();
            Patch ??= new();
            CommonTimer ??= new();
            PhaseInfo ??= new();
            EventLogo ??= new();
            Turn ??= new();
            Expand ??= new();

            BlueTeam.Complete();
            RedTeam.Complete();
            Patch.Complete();
            PhaseInfo.Complete();
        }
    }

    /// <summary>
    /// Style of the text that tells who is picking or banning. It is one line under the best of: the side and the number of the pick or ban
    /// are on either side of a sign that points to the team that is acting ("Blue side ◄ 2nd pick", "2nd pick ► Red side").
    /// The words are part of the style, the team and the number come from the draft.
    /// </summary>
    public sealed class ChampSelectTurnStyle : TextStyle
    {
        public bool Show { get; set; } = true;

        /// <summary>Words for the blue side.</summary>
        public string BlueSide { get; set; } = "Blue side";

        /// <summary>Words for the red side.</summary>
        public string RedSide { get; set; } = "Red side";

        /// <summary>Word after the number of a pick ("2nd pick").</summary>
        public string PickWord { get; set; } = "pick";

        /// <summary>Word after the number of a ban ("2nd ban").</summary>
        public string BanWord { get; set; } = "ban";

        /// <summary>Sign shown when the blue team is acting.</summary>
        public string BlueArrow { get; set; } = "\u25C4";

        /// <summary>Sign shown when the red team is acting.</summary>
        public string RedArrow { get; set; } = "\u25BA";
    }

    /// <summary>
    /// Style of the effect shown when a pick is locked in: its column gets wider for a while, the other columns of the team get narrower.
    /// </summary>
    public sealed class ChampSelectExpandStyle
    {
        public bool Enabled { get; set; } = true;

        /// <summary>Width of the column while it is wider, in pixels (a column is 316 px wide the rest of the time).</summary>
        public int Width { get; set; } = 630;

        /// <summary>How long the column stays wider, in seconds.</summary>
        public int DurationSeconds { get; set; } = 5;

        /// <summary>How long the column takes to get wider or narrower, in milliseconds.</summary>
        public int TransitionMs { get; set; } = 500;
    }
}
