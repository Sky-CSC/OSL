using Newtonsoft.Json;
using OSL_Overlay.Shared.Models;
using OSL_Overlay.Infrastructure.Styles;

namespace OSL_Overlay.Features.Fearless.Style
{
    /// <summary>
    /// Style of the Fearless view 2: one overlay for all the matches, so one style for the whole view.
    /// </summary>
    public class FearlessView2Style : IStyleCompletable
    {
        /// <summary>Path of the lane icons shown by default, from top to support.</summary>
        public static readonly string[] DefaultLaneImages =
        [
            "assets/positions/top/top_hover_white_white.png",
            "assets/positions/jungle/jungle_white.png",
            "assets/positions/mid/mid_hover_white_white.png",
            "assets/positions/adc/adc_hover_white_white.png",
            "assets/positions/support/supp_white.png"
        ];

        /// <summary>Title shown at the top of the overlay (text, font, color).</summary>
        public Text Title { get; set; } = new("Series Ban", "Anton", "#FFFFFF");

        /// <summary>Background of the whole overlay (color, gradient or image).</summary>
        public string Background { get; set; } = "linear-gradient(90deg, #063742 0%, #410E16 100%)";

        /// <summary>Border of the whole overlay, as a css declaration.</summary>
        public string Border { get; set; } = "border:10px solid #c99d53";

        /// <summary>Icon of each lane, from top to support (top, jungle, mid, adc, support).</summary>
        public List<string> LaneImages { get; set; } = [.. DefaultLaneImages];

        /// <summary>
        /// Fill what a style file may not contain (older or hand written file).
        /// </summary>
        public void Complete()
        {
            Title ??= new("Series Ban", "Anton", "#FFFFFF");
            Background ??= string.Empty;
            Border ??= string.Empty;
            LaneImages ??= [];
            while (LaneImages.Count < DefaultLaneImages.Length)
                LaneImages.Add(DefaultLaneImages[LaneImages.Count]);
        }

        /// <summary>
        /// Reader of the style file. A file written for the previous version (a list of matches) has no style for the whole view:
        /// the default one is used.
        /// </summary>
        public static FearlessView2Style? Parse(string json)
        {
            if (json.TrimStart().StartsWith('['))
                return new FearlessView2Style();

            return JsonConvert.DeserializeObject<FearlessView2Style>(json, new JsonSerializerSettings
            {
                ObjectCreationHandling = ObjectCreationHandling.Replace
            });
        }
    }
}
