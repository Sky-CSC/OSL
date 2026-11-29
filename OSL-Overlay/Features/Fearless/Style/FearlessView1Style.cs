using Newtonsoft.Json;
using OSL_Overlay.Shared.Models;
using OSL_Overlay.Infrastructure.Styles;

namespace OSL_Overlay.Features.Fearless.Style
{
    /// <summary>
    /// Style of the Fearless view 1: one style per game and per side (0 = blue, 1 = red).
    /// The file is a list of games, each one a list of 2 sides, as before. It contains style only: no match id, no champion.
    /// A game that has no style in the file takes a copy of the last one (see <see cref="Resolve"/>).
    /// </summary>
    public sealed class FearlessView1Style : List<List<FearlessSideStyle>>, IStyleCompletable
    {
        /// <summary>
        /// Style of a game and a side, to read (to draw the overlay or to show the settings).
        /// When the file has none, a copy of the last style of this side is returned: it is not stored, use <see cref="GetOrCreate"/> to change it.
        /// </summary>
        /// <param name="game">Index of the game</param>
        /// <param name="side">0 = blue, 1 = red</param>
        public FearlessSideStyle Resolve(int game, int side)
        {
            if (game >= 0 && game < Count && side >= 0 && side < this[game].Count)
                return this[game][side];

            return Fallback(game, side);
        }

        /// <summary>
        /// Style of a game and a side, to change. It is stored in the style (a copy of the last one if it does not exist yet).
        /// </summary>
        /// <param name="game">Index of the game</param>
        /// <param name="side">0 = blue, 1 = red</param>
        public FearlessSideStyle GetOrCreate(int game, int side)
        {
            EnsureGame(game);
            return this[game][side];
        }

        /// <inheritdoc />
        public void Complete()
        {
            RemoveAll(sides => sides is null);
            foreach (var sides in this)
            {
                sides.RemoveAll(side => side is null);
                foreach (var side in sides)
                    side.Complete();
            }
        }

        private void EnsureGame(int game)
        {
            while (Count <= game)
            {
                int index = Count;
                List<FearlessSideStyle> sides = [];
                Add(sides);
                sides.Add(Fallback(index, 0));
                sides.Add(Fallback(index, 1));
            }

            List<FearlessSideStyle> existing = this[game];
            while (existing.Count < 2)
                existing.Add(Fallback(game, existing.Count));
        }

        /// <summary>
        /// Copy of the last style of the side (or the default one), with the text "Game N".
        /// </summary>
        private FearlessSideStyle Fallback(int game, int side)
        {
            FearlessSideStyle? source = null;
            for (int g = Count - 1; g >= 0; g--)
            {
                if (side >= 0 && side < this[g].Count)
                {
                    source = this[g][side];
                    break;
                }
            }

            FearlessSideStyle copy = source?.Clone() ?? FearlessSideStyle.Default(side);
            copy.Text.Txt = $"Game {game + 1}";
            return copy;
        }
    }

    /// <summary>
    /// Style of one side of one game: the text, the line and the champions banned.
    /// </summary>
    public sealed class FearlessSideStyle
    {
        public Text Text { get; set; } = new();
        public string Background { get; set; } = string.Empty;
        public FearlessLineStyle Line { get; set; } = new();
        public string Border { get; set; } = string.Empty;

        /// <summary>
        /// Style of each champion, in the order top, jungle, mid, adc, support.
        /// </summary>
        public List<FearlessChampionStyle> Champions { get; set; } = [];

        /// <summary>
        /// Style of a champion (the default one if the file has none).
        /// </summary>
        public FearlessChampionStyle Champion(int index) =>
            index >= 0 && index < Champions.Count ? Champions[index] : FearlessChampionStyle.Default();

        /// <summary>
        /// Deep copy.
        /// </summary>
        public FearlessSideStyle Clone() =>
            JsonConvert.DeserializeObject<FearlessSideStyle>(JsonConvert.SerializeObject(this))!;

        /// <summary>
        /// Fill what a style file may not contain.
        /// </summary>
        public void Complete()
        {
            Text ??= new();
            Line ??= new();
            Champions ??= [];
            Champions.RemoveAll(champion => champion is null);
            foreach (var champion in Champions)
                champion.Complete();
        }

        /// <summary>
        /// Style used when there is no file or no entry for the game (same values as default.json).
        /// </summary>
        /// <param name="side">0 = blue, 1 = red</param>
        public static FearlessSideStyle Default(int side)
        {
            string color = side == 0 ? "#0B849E" : "#BE1E37";
            FearlessSideStyle style = new()
            {
                Text = new Text { Color = color, Align = side == 0 ? "left" : "right" },
                Line = new FearlessLineStyle { Background = color }
            };
            for (int i = 0; i < 5; i++)
                style.Champions.Add(FearlessChampionStyle.Default());
            return style;
        }
    }

    /// <summary>
    /// Line under the text.
    /// </summary>
    public sealed class FearlessLineStyle
    {
        public string Background { get; set; } = string.Empty;
        public string Border { get; set; } = string.Empty;
    }

    /// <summary>
    /// Style of one banned champion: filter, border and cross.
    /// </summary>
    public sealed class FearlessChampionStyle
    {
        public string Border { get; set; } = string.Empty;
        public string Greyscale { get; set; } = string.Empty;
        public Cross Cross { get; set; } = new();

        /// <summary>
        /// Fill what a style file may not contain.
        /// </summary>
        public void Complete()
        {
            Cross ??= new();
            Cross.Image ??= new();
        }

        /// <summary>
        /// Style used when there is no file or no entry (same values as default.json).
        /// </summary>
        public static FearlessChampionStyle Default() => new()
        {
            Greyscale = "#00000000",
            Cross = new Cross
            {
                GraphicLineColor = "#010A13",
                GraphicCrossColor = "#00000000",
                Width = "148%",
                Height = "5px",
                Rotate = "-48.6deg"
            }
        };
    }
}
