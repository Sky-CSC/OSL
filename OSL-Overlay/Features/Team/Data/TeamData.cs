namespace OSL_Overlay.Features.Team.Data
{
    /// <summary>
    /// A player of a team, as the overlays need him.
    /// </summary>
    /// <param name="ShowCustomName">True to show the custom name instead of the summoner name</param>
    /// <param name="Name">Custom name</param>
    /// <param name="Image">Path of the picture of the player</param>
    public sealed record TeamLaneData(bool ShowCustomName, string Name, string Image);

    /// <summary>
    /// A team as it is applied to the overlays (what the user sent with "Apply to overlay", a save or a file load).
    /// It never changes: the team being edited is <see cref="TeamInfo"/>.
    /// </summary>
    /// <param name="Name">Name of the team</param>
    /// <param name="Tag">Tag of the team</param>
    /// <param name="Coach">Name of the coach</param>
    /// <param name="Logo">Path of the logo</param>
    /// <param name="Lanes">The 5 players in the order top, jungle, mid, adc, support</param>
    public sealed record TeamData(string Name, string Tag, string Coach, string Logo, IReadOnlyList<TeamLaneData> Lanes)
    {
        /// <summary>
        /// Copy of a team being edited.
        /// </summary>
        public static TeamData From(TeamInfo info) => new(
            info.Name,
            info.Tag,
            info.Coach,
            info.Logo,
            [ToLane(info.Top), ToLane(info.Jungle), ToLane(info.Mid), ToLane(info.Adc), ToLane(info.Supp)]);

        private static TeamLaneData ToLane(Lane lane) => new(lane.ShowCustomName, lane.Name, lane.Image);
    }
}
