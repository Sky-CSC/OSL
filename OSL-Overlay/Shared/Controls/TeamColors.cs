using OSL_Overlay.Shared.Models;

namespace OSL_Overlay.Shared.Controls;

/// <summary>
/// Colors of the two sides, used everywhere in the management pages (blue team / red team).
/// </summary>
public static class TeamColors
{
    public const string Blue = "#0B849E";
    public const string Red = "#BE1E37";

    /// <summary>Accent of a side: 0 = blue, 1 = red.</summary>
    public static string Of(int side) => side == 0 ? Blue : Red;

    /// <summary>Accent of a side.</summary>
    public static string Of(TeamSide side) => side == TeamSide.Blue ? Blue : Red;
}
