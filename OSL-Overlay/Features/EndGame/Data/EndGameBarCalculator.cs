using System.Globalization;

namespace OSL_Overlay.Features.EndGame.Data
{
    /// <summary>
    /// Size of the bars drawn for the statistic of the players (shared by the views of the end of game).
    /// The longest bar is the one of the best player of the two teams.
    /// </summary>
    public static class EndGameBarCalculator
    {
        /// <summary>
        /// Numeric value of a statistic. "True" is 1, "False" is 0, an empty or unreadable value is 0.
        /// </summary>
        public static double ParseStat(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return 0;
            if (value.Equals("True", StringComparison.OrdinalIgnoreCase))
                return 1;
            if (value.Equals("False", StringComparison.OrdinalIgnoreCase))
                return 0;

            if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed)
                || double.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out parsed))
                return Math.Max(0, parsed);

            return 0;
        }

        /// <summary>
        /// Best value of the players of the two teams.
        /// </summary>
        public static double Max(IEnumerable<EndGamePlayerData> blue, IEnumerable<EndGamePlayerData> red)
        {
            return blue.Concat(red)
                       .Select(player => ParseStat(player.Stat))
                       .DefaultIfEmpty(0)
                       .Max();
        }

        /// <summary>
        /// Width of the bar of a player, as a css percentage ("0%" when nothing can be drawn).
        /// </summary>
        public static string Width(string? value, double max)
        {
            if (max <= 0)
                return "0%";

            double width = Math.Clamp(ParseStat(value) / max * 100, 0, 100);
            return width.ToString("0.##", CultureInfo.InvariantCulture) + "%";
        }
    }
}
