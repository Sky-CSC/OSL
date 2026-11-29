
namespace OSL_Overlay.Shared.Models
{
    /// <summary>
    /// Style of a text: its font and its color. The words of the text come from the data, not from the style.
    /// </summary>
    public class TextStyle
    {
        public string Font { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;

        /// <summary>
        /// Text to draw with this style.
        /// </summary>
        /// <param name="txt">Words of the text</param>
        public Text ToText(string txt) => new(txt, Font, Color);
    }

    /// <summary>
    /// Style of a text drawn in a box: font, color, background and border.
    /// </summary>
    public class BoxTextStyle : TextStyle
    {
        public string Background { get; set; } = string.Empty;
        public string Border { get; set; } = string.Empty;

        /// <summary>
        /// Text to draw with this style.
        /// </summary>
        /// <param name="txt">Words of the text</param>
        public new Text ToText(string txt) => new(txt, Font, Color, Background, Border, string.Empty);
    }

    /// <summary>
    /// Style of a label: the words of the label are part of the style (they do not change with the game).
    /// </summary>
    public class LabelStyle : TextStyle
    {
        public string Txt { get; set; } = string.Empty;

        /// <summary>
        /// Label to draw.
        /// </summary>
        public Text ToText() => new(Txt, Font, Color);
    }

    /// <summary>
    /// Background and border of a box.
    /// </summary>
    public class BoxStyle
    {
        public string Background { get; set; } = string.Empty;
        public string Border { get; set; } = string.Empty;
    }
}
