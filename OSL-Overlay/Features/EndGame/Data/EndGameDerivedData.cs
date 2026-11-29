namespace OSL_Overlay.Features.EndGame.Data
{
    /// <summary>
    /// Values the views need that are computed from the data of the game (nothing is stored: the data service does not change).
    /// </summary>
    public static class EndGameDerivedData
    {
        private static readonly HashSet<string> DrakeTypes =
        [
            "AIR_DRAGON", "CHEMTECH_DRAGON", "EARTH_DRAGON", "FIRE_DRAGON", "HEXTECH_DRAGON", "WATER_DRAGON"
        ];

        /// <summary>
        /// Kills of a team, read from its KDA (e.g. "23/7/57" gives 23). 0 when the KDA is empty or unreadable.
        /// </summary>
        public static int Kills(string? kda)
        {
            if (string.IsNullOrWhiteSpace(kda))
                return 0;

            string kills = kda.Split('/')[0].Trim();
            return int.TryParse(kills, out int value) ? value : 0;
        }

        /// <summary>
        /// Number of (non elder) dragons killed by each team.
        /// </summary>
        public static EndGameCountData Drakes(IEnumerable<EndGameEventData> events)
        {
            EndGameCountData count = new();
            foreach (EndGameEventData evnt in events)
            {
                if (!DrakeTypes.Contains(evnt.Type))
                    continue;

                if (evnt.TeamId == 100)
                    count.Blue++;
                else if (evnt.TeamId == 200)
                    count.Red++;
            }
            return count;
        }
    }
}
