namespace OSL_Overlay.Features.Bo.Data
{
    /// <summary>
    /// Best of of a team, as it is edited in the page (not yet applied to the overlays).
    /// </summary>
    public class BoInfo
    {
        /// <summary>
        /// Number of games of the best of
        /// </summary>
        public int NbGames { get; set; }

        /// <summary>
        /// Text of the best of
        /// </summary>
        public string Text { get; set; } = string.Empty;

        /// <summary>
        /// Number of games won
        /// </summary>
        public int Win { get; set; }
    }
}
