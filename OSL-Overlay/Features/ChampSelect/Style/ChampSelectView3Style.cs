using OSL_Overlay.Infrastructure.Styles;
using OSL_Overlay.Shared.Models;

namespace OSL_Overlay.Features.ChampSelect.Style
{
    /// <summary>
    /// Style of the champion select view 3. It contains style only (colors, fonts, borders, what is shown or hidden):
    /// no player, no champion, no team. The style of a team, of a pick, of a ban, of the best of and of the patch is the one of the view 1,
    /// so the same components draw them. The coach and the timer of the team style are not used by this view.
    /// </summary>
    public sealed class ChampSelectView3Style : IStyleCompletable
    {
        public string Background { get; set; } = string.Empty;

        /// <summary>Background of the bar at the bottom of the overlay.</summary>
        public string BarBackground { get; set; } = string.Empty;

        /// <summary>Thin line at the very bottom of the bar.</summary>
        public string LineBackground { get; set; } = string.Empty;

        /// <summary>Background of the bar at the top of the overlay (decoration only, nothing is written in it).</summary>
        public string TopBarBackground { get; set; } = string.Empty;

        /// <summary>Thin line at the very top of the top bar.</summary>
        public string TopLineBackground { get; set; } = string.Empty;

        public ChampSelectTeamStyle BlueTeam { get; set; } = new();
        public ChampSelectTeamStyle RedTeam { get; set; } = new();

        /// <summary>Words written before the bans and the picks of the blue team.</summary>
        public ChampSelectLabelsStyle BlueLabels { get; set; } = new();

        /// <summary>Words written before the bans and the picks of the red team.</summary>
        public ChampSelectLabelsStyle RedLabels { get; set; } = new();

        public ChampSelectPatchStyle Patch { get; set; } = new();
        public ChampSelectPhaseStyle PhaseInfo { get; set; } = new();

        /// <inheritdoc />
        public void Complete()
        {
            Background ??= string.Empty;
            BarBackground ??= string.Empty;
            LineBackground ??= string.Empty;
            TopBarBackground ??= string.Empty;
            TopLineBackground ??= string.Empty;
            BlueTeam ??= new();
            RedTeam ??= new();
            BlueLabels ??= new();
            RedLabels ??= new();
            Patch ??= new();
            PhaseInfo ??= new();

            BlueTeam.Complete();
            RedTeam.Complete();
            Patch.Complete();
            PhaseInfo.Complete();
        }
    }

    /// <summary>
    /// Words written before the row of bans and before the row of picks of a team (e.g. "BANS" and "PICK").
    /// </summary>
    public sealed class ChampSelectLabelsStyle
    {
        public bool Show { get; set; } = true;
        public LabelStyle Bans { get; set; } = new();
        public LabelStyle Pick { get; set; } = new();
    }
}
