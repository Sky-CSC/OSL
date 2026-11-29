using Newtonsoft.Json;
using OSL_Utils;

namespace OSL_Overlay.Infrastructure.Styles
{
    /// <summary>
    /// A style class that can fill what a style file may not contain (older or hand written file).
    /// </summary>
    public interface IStyleCompletable
    {
        void Complete();
    }

    /// <summary>
    /// Holds the style of one overlay view and the style file it comes from.
    /// It replaces the LoadStyle / SaveStyle / CurrentFile / OnChange code that was copied in each view state.
    /// The style class contains only style (colors, fonts, borders, labels): never data of a game.
    /// </summary>
    /// <typeparam name="TStyle">Style class of the view</typeparam>
    public sealed class StyleStore<TStyle> : IChangeNotifier where TStyle : class, new()
    {
        private static readonly Logger _logger = new("StyleStore");

        /// <summary>
        /// Without Replace, the default values of the lists of the style class would be completed by the file instead of replaced.
        /// </summary>
        private static readonly JsonSerializerSettings ReadSettings = new()
        {
            ObjectCreationHandling = ObjectCreationHandling.Replace
        };

        private readonly object _lock = new();
        private readonly Func<string, TStyle?>? _parse;
        private string _savedSnapshot;

        /// <summary>
        /// Style in use. Edit it with <see cref="Edit"/> so the views are told.
        /// </summary>
        public TStyle Current { get; private set; } = new();

        /// <summary>
        /// Path of the style file in use (what StyleManager of OSL-UI expects as CurrentFile).
        /// </summary>
        public string CurrentFile { get; private set; }

        /// <summary>
        /// True when the style in use differs from the file it was loaded from or saved in
        /// (what StyleManager of OSL-UI expects as Modified).
        /// </summary>
        public bool IsModified
        {
            get
            {
                lock (_lock)
                {
                    return Snapshot(Current) != _savedSnapshot;
                }
            }
        }

        /// <inheritdoc />
        public event Action? OnChange;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="defaultFile">Style file used until another one is selected</param>
        /// <param name="parse">Optional reader of the file content, for a file written with an older shape. Null = standard json.</param>
        public StyleStore(string defaultFile, Func<string, TStyle?>? parse = null)
        {
            CurrentFile = defaultFile;
            _parse = parse;
            Complete(Current);
            _savedSnapshot = Snapshot(Current);
        }

        /// <summary>
        /// Load a style file (called by StyleManager when a file is selected).
        /// The style in use is kept when the file cannot be read.
        /// </summary>
        /// <param name="path">Path of the style file</param>
        /// <returns>True if the file was loaded</returns>
        public bool Load(string path)
        {
            string? json = OSL_Utils.File.Read(path);
            if (json == null)
                return false;

            TStyle? style;
            try
            {
                style = _parse != null
                    ? _parse(json)
                    : JsonConvert.DeserializeObject<TStyle>(json, ReadSettings);
            }
            catch (JsonException e)
            {
                _logger.Log(LoggingLevel.ERROR, nameof(Load), $"Style file {path} is not valid, {e.Message}");
                return false;
            }

            if (style == null)
                return false;

            Complete(style);
            lock (_lock)
            {
                Current = style;
                CurrentFile = path;
                _savedSnapshot = Snapshot(style);
            }
            OnChange?.Invoke();
            return true;
        }

        /// <summary>
        /// Load again the file in use: the changes not saved are discarded.
        /// </summary>
        public bool Reload() => Load(CurrentFile);

        /// <summary>
        /// Save the style in use in a file (called by StyleManager for "Save" and "Save as new").
        /// </summary>
        /// <param name="path">Path of the style file</param>
        /// <returns>True if the file was written</returns>
        public bool Save(string path)
        {
            string json;
            lock (_lock)
            {
                json = JsonConvert.SerializeObject(Current, Formatting.Indented);
            }

            if (!OSL_Utils.File.Write(path, json))
                return false;

            lock (_lock)
            {
                CurrentFile = path;
                _savedSnapshot = Snapshot(Current);
            }
            OnChange?.Invoke();
            return true;
        }

        /// <summary>
        /// Change the style in use (called by the Customize pages), then tell the views.
        /// </summary>
        /// <param name="edit">Change to apply to the style</param>
        public void Edit(Action<TStyle> edit)
        {
            lock (_lock)
            {
                edit(Current);
            }
            OnChange?.Invoke();
        }

        private static void Complete(TStyle style)
        {
            if (style is IStyleCompletable completable)
                completable.Complete();
        }

        private static string Snapshot(TStyle style) => JsonConvert.SerializeObject(style);
    }
}
