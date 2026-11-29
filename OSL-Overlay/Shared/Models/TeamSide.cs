namespace OSL_Overlay.Shared.Models
{
    /// <summary>
    /// Side of a team in the game: the blue team or the red team.
    /// </summary>
    public enum TeamSide
    {
        /// <summary>Blue team</summary>
        Blue,
        /// <summary>Red team</summary>
        Red
    }

    /// <summary>
    /// Texts linked to a <see cref="TeamSide"/>.
    /// </summary>
    public static class TeamSideExtensions
    {
        /// <summary>Title of the side in the pages ("Blue Team" / "Red Team").</summary>
        public static string Title(this TeamSide side) => side == TeamSide.Blue ? "Blue Team" : "Red Team";

        /// <summary>Id of the HTML element of the side ("blue-side" / "red-side"), used to link to it.</summary>
        public static string AnchorId(this TeamSide side) => side == TeamSide.Blue ? "blue-side" : "red-side";
    }
}
