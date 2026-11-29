
namespace OSL_Overlay.Shared.Models
{
    /// <summary>
    /// Builds the text to draw from a text of a style (the style files hold <see cref="Text"/> objects, edited by the Customize pages).
    /// Only the attributes the Customize page of the text lets the user change are used.
    /// </summary>
    public static class TextExtensions
    {
        /// <summary>Label: the words come from the style. Font and color are used.</summary>
        public static Text Label(this Text style) => new(style.Txt, style.Font, style.Color);

        /// <summary>Label with a border: the words come from the style. Font, color and border are used.</summary>
        public static Text LabelWithBorder(this Text style) =>
            new(style.Txt, style.Font, style.Color, string.Empty, style.Border, string.Empty);

        /// <summary>Text whose words come from the data. Font and color are used.</summary>
        public static Text WithWords(this Text style, string words) => new(words, style.Font, style.Color);
    }
}
