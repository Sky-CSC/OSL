
namespace OSL_Overlay.Shared.Models
{
    /// <summary>
    /// Short form of the numbers shown by the overlays (1200 gives 1,2K, 1500000 gives 1,5M).
    /// </summary>
    public static class StatFormat
    {
        /// <summary>
        /// Short form of a number written as a string. A text that is not a number is returned as it is.
        /// </summary>
        public static string Format(string stat)
        {
            try
            {
                double value = Convert.ToDouble(stat);
                if (value > 1000000)
                {
                    return $"{Math.Round(value / 1000000, 1)}M";
                }
                else if (value > 1000)
                {
                    return $"{Math.Round(value / 1000, 1)}K";
                }
                return stat;
            }
            catch
            {
                return stat;
            }
        }

        /// <summary>
        /// Short form of the value of a text (True and False are shown as 1 and 0), with the style of the text.
        /// </summary>
        public static Text Format(Text stat)
        {
            string text = stat.Txt;
            try
            {
                if (stat.Txt.Equals("False"))
                {
                    text = "0";
                }
                else if (stat.Txt.Equals("True"))
                {
                    text = "1";
                }
                else if (stat.Txt != string.Empty && Convert.ToDouble(stat.Txt) > 1000000)
                {
                    text = $"{Math.Round(Convert.ToDouble(text) / 1000000, 1)}M";
                }
                else if (stat.Txt != string.Empty && Convert.ToDouble(stat.Txt) > 1000)
                {
                    text = $"{Math.Round(Convert.ToDouble(text) / 1000, 1)}K";
                }
            }
            catch
            {
                text = "0";
            }
            return new(text, stat.Font, stat.Color, stat.Background, stat.Border, stat.Align);
        }
    }
}
