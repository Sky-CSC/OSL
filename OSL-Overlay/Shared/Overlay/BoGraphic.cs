using OSL_Overlay.Shared.Models;

namespace OSL_Overlay.Shared.Overlay
{
    /// <summary>
    /// What <c>BoGraphicSlot</c> draws: the games of a best of, won or still to play.
    /// </summary>
    public class BoGraphic
    {
        /// <summary>
        /// Show the best of
        /// </summary>
        public bool Show { get; set; }

        /// <summary>
        /// Number of games of the best of
        /// </summary>
        public int NbMatchForWin { get; set; }

        /// <summary>
        /// Number of games won
        /// </summary>
        public int NbWin { get; set; }

        /// <summary>
        /// Box of a game won (background and border)
        /// </summary>
        public Text Win { get; set; } = new();

        /// <summary>
        /// Box of a game not played (background and border)
        /// </summary>
        public Text Undef { get; set; } = new();
    }
}
