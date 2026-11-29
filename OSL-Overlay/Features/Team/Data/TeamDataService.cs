using Newtonsoft.Json;
using System.Text.RegularExpressions;
using OSL_Overlay.Infrastructure;
using OSL_Overlay.Shared.Models;
using OSL_UI.Images;

namespace OSL_Overlay.Features.Team.Data
{
    /// <summary>
    /// Team managements. The blue team and the red team are handled the same way: every action takes the <see cref="TeamSide"/> to work on.
    /// </summary>
    public sealed class TeamDataService : IChangeNotifier, IImageUsageSource
    {
        /// <summary>
        /// Everything the service knows about one side.
        /// </summary>
        private sealed class TeamSlot
        {
            /// <summary>Team being edited</summary>
            public TeamInfo Info = new();

            /// <summary>File the team was loaded from or saved to</summary>
            public string? File;

            /// <summary>Content of the team when it was last loaded or saved, to detect unsaved changes</summary>
            public string SavedSnapshot = Snapshot(new TeamInfo());

            /// <summary>
            /// Team as it is applied to the overlays: replaced (never modified) when the user applies, saves or loads a team
            /// </summary>
            public volatile TeamData Applied = TeamData.From(new TeamInfo());
        }

        private readonly TeamSlot _blue = new();
        private readonly TeamSlot _red = new();

        /// <summary>
        /// Blue team being edited
        /// </summary>
        public TeamInfo BlueInfo => _blue.Info;

        /// <summary>
        /// Red team being edited
        /// </summary>
        public TeamInfo RedInfo => _red.Info;

        /// <summary>
        /// Blue team applied to the overlays. It is a snapshot: it never changes, read it once per render.
        /// </summary>
        public TeamData Blue => _blue.Applied;

        /// <summary>
        /// Red team applied to the overlays. It is a snapshot: it never changes, read it once per render.
        /// </summary>
        public TeamData Red => _red.Applied;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="images">Where the images of the teams are saved</param>
        public TeamDataService(IImageStore images)
        {
            _images = images;
        }

        private readonly IImageStore _images;

        /// <summary>Folder (in the web folder) of the images of the teams: one sub-folder for each team.</summary>
        private const string TeamsFolder = "data/teams";

        public event Action? OnChange;

        /// <summary>
        /// Tell the pages and the overlays that the teams changed
        /// </summary>
        public void NotifyChanged() => OnChange?.Invoke();

        private TeamSlot Slot(TeamSide side) => side == TeamSide.Blue ? _blue : _red;

        /// <summary>
        /// Team being edited
        /// </summary>
        /// <param name="side">Side of the team</param>
        public TeamInfo GetInfo(TeamSide side) => Slot(side).Info;

        /// <summary>
        /// File the team was loaded from or saved to, null when there is none
        /// </summary>
        /// <param name="side">Side of the team</param>
        public string? GetFile(TeamSide side) => Slot(side).File;

        /// <summary>
        /// True when the team was edited since it was last loaded or saved
        /// </summary>
        /// <param name="side">Side of the team</param>
        public bool IsModified(TeamSide side)
        {
            TeamSlot slot = Slot(side);
            return Snapshot(slot.Info) != slot.SavedSnapshot;
        }

        /// <summary>
        /// True when every lane of the team shows its custom name
        /// </summary>
        /// <param name="side">Side of the team</param>
        public bool AllCustomNamesDisplayed(TeamSide side) => Lanes(GetInfo(side)).All(l => l.Lane.ShowCustomName);

        /// <summary>
        /// Display or hide the custom names of a team
        /// </summary>
        /// <param name="side">Side of the team</param>
        /// <param name="display">True to display the custom names</param>
        public void DisplayCustomNames(TeamSide side, bool display)
        {
            foreach (var (_, lane) in Lanes(GetInfo(side)))
                lane.ShowCustomName = display;
        }

        /// <summary>
        /// Select a file for a team
        /// </summary>
        /// <param name="side">Side of the team</param>
        /// <param name="filePath">File to load</param>
        public void FileSelected(TeamSide side, string filePath)
        {
            string? json = OSL_Utils.File.Read(filePath);
            if (json == null)
                return;

            TeamSlot slot = Slot(side);
            var info = JsonConvert.DeserializeObject<TeamInfo>(json);
            if (info != null)
            {
                // Apply to the overlays
                slot.Applied = TeamData.From(info);
                slot.Info = info;
                slot.SavedSnapshot = Snapshot(info);
            }
            slot.File = filePath;

            NotifyChanged();
        }

        /// <summary>
        /// Save a team to a file. The images chosen in the page are copied in the folder of the team.
        /// </summary>
        /// <param name="side">Side of the team</param>
        /// <param name="filePath">File to write</param>
        public void Save(TeamSide side, string filePath)
        {
            TeamSlot slot = Slot(side);
            TeamInfo info = slot.Info;
            if (string.IsNullOrWhiteSpace(info.Name))
                return;

            // One folder for each team, named after the team (cleaned: the name is typed by the user)
            string folder = $"{TeamsFolder}/{ImageNames.Folder(info.Name, "team")}";

            // Folders the images come from now: after a rename of the team they have to be cleaned
            List<string> previousFolders = ImagePaths(info).Select(FolderOf).Where(f => f.StartsWith(TeamsFolder + "/", StringComparison.OrdinalIgnoreCase)).ToList();

            // Put the images in the folder of the team (a new name each time an image is replaced)
            info.Logo = _images.Commit(info.Logo, folder, "logo");
            foreach (var (key, lane) in Lanes(info))
                lane.Image = _images.Commit(lane.Image, folder, key);

            // Convert data to json
            string json = JsonConvert.SerializeObject(info, Formatting.Indented);
            OSL_Utils.File.Write(filePath, json);
            slot.File = filePath;
            slot.SavedSnapshot = Snapshot(info);

            // Apply to the overlays
            slot.Applied = TeamData.From(info);

            // Only now (the file is written and the overlays have the new images): delete the images that nothing uses any more
            foreach (string cleaned in previousFolders.Append(folder).Distinct(StringComparer.OrdinalIgnoreCase))
                _images.RemoveUnreferenced(cleaned, TeamsFolder, GetImagePathsInUse(), IsManagedImageName);

            NotifyChanged();
        }

        /// <summary>
        /// Send the current team to the overlays without saving it to a file
        /// </summary>
        /// <param name="side">Side of the team</param>
        public void Apply(TeamSide side)
        {
            TeamSlot slot = Slot(side);
            slot.Applied = TeamData.From(slot.Info);
            NotifyChanged();
        }

        /// <summary>
        /// Swap blue and red teams
        /// </summary>
        public void SwapTeams()
        {
            string? blue = _blue.File;
            string? red = _red.File;
            if (blue != null && red != null)
            {
                FileSelected(TeamSide.Blue, red);
                FileSelected(TeamSide.Red, blue);
            }
        }

        /// <summary>
        /// The 5 lanes of a team, with the name used for the file of the image of each one
        /// </summary>
        private static (string Key, Lane Lane)[] Lanes(TeamInfo info) =>
        [
            ("top", info.Top),
            ("jungle", info.Jungle),
            ("mid", info.Mid),
            ("adc", info.Adc),
            ("supp", info.Supp)
        ];

        private static string Snapshot(TeamInfo info) => JsonConvert.SerializeObject(info);

        /// <inheritdoc />
        public IEnumerable<string> GetImagePathsInUse() =>
            new[] { _blue, _red }.SelectMany(slot => ImagePaths(slot.Info)
                .Concat(slot.Applied.Lanes.Select(l => l.Image))
                .Append(slot.Applied.Logo));

        /// <summary>
        /// Paths of the images of a team: the logo and the picture of each player
        /// </summary>
        private static IEnumerable<string> ImagePaths(TeamInfo info) =>
            Lanes(info).Select(l => l.Lane.Image).Append(info.Logo).Where(path => !string.IsNullOrWhiteSpace(path));

        /// <summary>
        /// Names the application gives to the images of a team ("logo.png", "top-3fa9c1d2.png"...): any other file of the
        /// folder was put there by the user and is never deleted.
        /// </summary>
        private static readonly Regex ManagedName = new(@"^(logo|top|jungle|mid|adc|supp)(-[0-9a-f]{8})?\.[a-z]+$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static bool IsManagedImageName(string fileName) => ManagedName.IsMatch(fileName);

        /// <summary>
        /// Folder of an image path ("data/teams/Skynet/logo.png" gives "data/teams/Skynet")
        /// </summary>
        private static string FolderOf(string path)
        {
            string normalized = path.Replace('\\', '/');
            int index = normalized.LastIndexOf('/');
            return index < 0 ? string.Empty : normalized[..index];
        }
    }
}
