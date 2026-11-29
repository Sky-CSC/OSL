namespace OSL_Overlay.Features.Fearless.Data
{
    /// <summary>
    /// The champions of one team of a game (the 5 ids in the order top, jungle, mid, adc, support; 0 = unknown).
    /// </summary>
    public sealed record FearlessTeam(IReadOnlyList<int> ChampionIds);

    /// <summary>
    /// One game of the series: what comes from OSL-Server. No style, no image path.
    /// </summary>
    /// <param name="MatchId">Id of the match (0 = the champions were set by hand)</param>
    /// <param name="Blue">Blue team (100)</param>
    /// <param name="Red">Red team (200)</param>
    public sealed record FearlessGame(long MatchId, FearlessTeam Blue, FearlessTeam Red)
    {
        /// <summary>
        /// Team of a side: 0 = blue, 1 = red.
        /// </summary>
        public FearlessTeam Team(int side) => side == 0 ? Blue : Red;
    }
}
