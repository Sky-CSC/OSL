using OSL_Overlay.Infrastructure;
using OSL_Overlay.Shared.Models;

namespace OSL_Overlay.Features.Bo.Data
{
    /// <summary>
    /// Best of as it is applied to the overlays.
    /// </summary>
    /// <param name="Games">Number of games of the best of</param>
    /// <param name="Wins">Number of games won</param>
    public sealed record BoData(int Games, int Wins);

    /// <summary>
    /// Best of of the two teams. The page edits the <see cref="BoInfo"/> of a side (<see cref="GetInfo"/>);
    /// the overlays get the values when the user clicks Apply (<see cref="Blue"/> and <see cref="Red"/>).
    /// </summary>
    public sealed class BoDataService : IChangeNotifier
    {
        private volatile BoData _blue = new(0, 0);
        private volatile BoData _red = new(0, 0);

        /// <summary>
        /// Blue best of being edited
        /// </summary>
        public BoInfo BlueInfo { get; set; } = new();

        /// <summary>
        /// Red best of being edited
        /// </summary>
        public BoInfo RedInfo { get; set; } = new();

        /// <summary>
        /// Blue best of applied to the overlays. It is a snapshot: it never changes, read it once per render.
        /// </summary>
        public BoData Blue => _blue;

        /// <summary>
        /// Red best of applied to the overlays. It is a snapshot: it never changes, read it once per render.
        /// </summary>
        public BoData Red => _red;

        /// <inheritdoc />
        public event Action? OnChange;

        /// <summary>
        /// Tell the page and the overlays that the best of changed
        /// </summary>
        public void NotifyChanged() => OnChange?.Invoke();

        /// <summary>
        /// Best of being edited
        /// </summary>
        /// <param name="side">Side of the team</param>
        public BoInfo GetInfo(TeamSide side) => side == TeamSide.Blue ? BlueInfo : RedInfo;

        /// <summary>
        /// Apply the best of of a side to the overlays
        /// </summary>
        /// <param name="side">Side of the team</param>
        public void Apply(TeamSide side)
        {
            BoInfo info = GetInfo(side);
            var data = new BoData(info.NbGames, info.Win);

            if (side == TeamSide.Blue)
                _blue = data;
            else
                _red = data;

            NotifyChanged();
        }

        /// <summary>
        /// Reset the best of of a side (and apply it to the overlays)
        /// </summary>
        /// <param name="side">Side of the team</param>
        public void Reset(TeamSide side)
        {
            BoInfo info = GetInfo(side);
            info.Text = "";
            info.NbGames = 0;
            info.Win = 0;
            Apply(side);
        }

        /// <summary>
        /// Swap the blue and the red best of
        /// </summary>
        public void SwapBo()
        {
            (RedInfo, BlueInfo) = (BlueInfo, RedInfo);
            Apply(TeamSide.Blue);
            Apply(TeamSide.Red);
        }
    }
}
