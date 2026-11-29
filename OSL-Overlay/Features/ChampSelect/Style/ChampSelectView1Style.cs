using OSL_Overlay.Shared.Models;
using OSL_Overlay.Infrastructure.Styles;
using OSL_Overlay.Shared.Models;

namespace OSL_Overlay.Features.ChampSelect.Style
{
    /// <summary>
    /// Style of the champion select view 1. It contains style only (colors, fonts, borders, images of the decoration, what is shown or hidden):
    /// no player, no champion, no team. The names are the same as in the style files written before, so these files can still be read.
    /// </summary>
    public sealed class ChampSelectView1Style : IStyleCompletable
    {
        /// <summary>Number of picks and of bans of a team.</summary>
        public const int SlotsPerTeam = 5;

        public string Background { get; set; } = string.Empty;
        public string TeamsBackground { get; set; } = string.Empty;
        public ChampSelectTeamStyle BlueTeam { get; set; } = new();
        public ChampSelectTeamStyle RedTeam { get; set; } = new();
        public ChampSelectPatchStyle Patch { get; set; } = new();
        public ChampSelectTimerStyle CommonTimer { get; set; } = new();
        public ChampSelectPhaseStyle PhaseInfo { get; set; } = new();
        public TextStyle Vs { get; set; } = new();

        /// <inheritdoc />
        public void Complete()
        {
            Background ??= string.Empty;
            TeamsBackground ??= string.Empty;
            BlueTeam ??= new();
            RedTeam ??= new();
            Patch ??= new();
            CommonTimer ??= new();
            PhaseInfo ??= new();
            Vs ??= new();

            BlueTeam.Complete();
            RedTeam.Complete();
            Patch.Complete();
            PhaseInfo.Complete();
        }
    }

    /// <summary>
    /// Style of one team: its identity, its picks and bans, its coach, its timer and its best of.
    /// </summary>
    public sealed class ChampSelectTeamStyle
    {
        /// <summary>Css class of the side ("blue-side" or "red-side").</summary>
        public string Side { get; set; } = string.Empty;
        public string Background { get; set; } = string.Empty;
        public string BanBackground { get; set; } = string.Empty;
        public bool ShowLogo { get; set; } = true;
        public bool ShowName { get; set; } = false;
        public bool ShowTag { get; set; } = true;
        public TextStyle Name { get; set; } = new();
        public TextStyle Tag { get; set; } = new();
        public ChampSelectBoStyle BoGraphic { get; set; } = new();
        public ChampSelectCoachStyle Coach { get; set; } = new();
        public ChampSelectTimerStyle Timer { get; set; } = new();
        public List<ChampSelectBanStyle> Bans { get; set; } = [];
        public List<ChampSelectPickStyle> Picks { get; set; } = [];

        /// <summary>Style of a pick (the default one if the style has none).</summary>
        public ChampSelectPickStyle PickAt(int index) => index >= 0 && index < Picks.Count ? Picks[index] : new();

        /// <summary>Style of a ban (the default one if the style has none).</summary>
        public ChampSelectBanStyle BanAt(int index) => index >= 0 && index < Bans.Count ? Bans[index] : new();

        /// <summary>
        /// Fill what a style file may not contain: the 5 picks and the 5 bans are always there.
        /// </summary>
        public void Complete()
        {
            Side ??= string.Empty;
            Background ??= string.Empty;
            BanBackground ??= string.Empty;
            Name ??= new();
            Tag ??= new();
            BoGraphic ??= new();
            BoGraphic.Complete();
            Coach ??= new();
            Coach.Complete();
            Timer ??= new();

            Bans ??= [];
            Bans.RemoveAll(ban => ban is null);
            foreach (var ban in Bans)
                ban.Complete();
            while (Bans.Count < ChampSelectView1Style.SlotsPerTeam)
                Bans.Add(new());

            Picks ??= [];
            Picks.RemoveAll(pick => pick is null);
            foreach (var pick in Picks)
                pick.Complete();
            while (Picks.Count < ChampSelectView1Style.SlotsPerTeam)
                Picks.Add(new());
        }
    }

    /// <summary>
    /// Style of a ban.
    /// </summary>
    public sealed class ChampSelectBanStyle
    {
        public string BanImage { get; set; } = string.Empty;
        public string BackgroundColor { get; set; } = string.Empty;
        public string BlinkColor { get; set; } = string.Empty;
        public string BorderBanning { get; set; } = string.Empty;
        public string Greyscale { get; set; } = string.Empty;
        public string BorderCompleted { get; set; } = string.Empty;
        public Cross Cross { get; set; } = new();

        public void Complete()
        {
            Cross ??= new();
            Cross.Image ??= new();
        }
    }

    /// <summary>
    /// Style of a pick.
    /// </summary>
    public sealed class ChampSelectPickStyle
    {
        public string BorderImage { get; set; } = string.Empty;
        public bool ShowLane { get; set; } = true;
        public string LaneImage { get; set; } = string.Empty;
        public bool ShowSummonerSpells { get; set; } = false;
        public string BlinkColor { get; set; } = string.Empty;
        public BoxTextStyle Name { get; set; } = new();
        public TextStyle Action { get; set; } = new();

        public void Complete()
        {
            Name ??= new();
            Action ??= new();
        }
    }

    /// <summary>
    /// Style of the box of the coach.
    /// </summary>
    public sealed class ChampSelectCoachStyle
    {
        public bool Show { get; set; } = false;
        public string Background { get; set; } = string.Empty;
        public string Border { get; set; } = string.Empty;

        /// <summary>Label before the name of the coach (e.g. "Coach").</summary>
        public LabelStyle Text { get; set; } = new();
        public TextStyle Name { get; set; } = new();

        public void Complete()
        {
            Text ??= new();
            Name ??= new();
        }
    }

    /// <summary>
    /// Style of the best of of a team: the boxes of the games won and still to play.
    /// </summary>
    public sealed class ChampSelectBoStyle
    {
        public bool Show { get; set; } = false;
        public BoxStyle Win { get; set; } = new();
        public BoxStyle Undef { get; set; } = new();

        public void Complete()
        {
            Win ??= new();
            Undef ??= new();
        }
    }

    /// <summary>
    /// Style of a timer bar.
    /// </summary>
    public sealed class ChampSelectTimerStyle
    {
        public string Direction { get; set; } = string.Empty;
        public string BarColor { get; set; } = string.Empty;
        public string FillColor { get; set; } = string.Empty;
    }

    /// <summary>
    /// Style of the box of the patch.
    /// </summary>
    public sealed class ChampSelectPatchStyle
    {
        public bool Show { get; set; } = true;
        public string BackgroundColor { get; set; } = string.Empty;
        public string BorderColor { get; set; } = string.Empty;
        public TextStyle PatchInfo { get; set; } = new();
        public TextStyle Version { get; set; } = new();

        public void Complete()
        {
            PatchInfo ??= new();
            Version ??= new();
        }
    }

    /// <summary>
    /// Style of the phase of the draft.
    /// </summary>
    public sealed class ChampSelectPhaseStyle
    {
        public TextStyle Phase { get; set; } = new();

        public void Complete()
        {
            Phase ??= new();
        }
    }
}
