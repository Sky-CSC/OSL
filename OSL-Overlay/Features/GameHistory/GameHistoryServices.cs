using OSL_Overlay.Features.GameHistory.Data;

namespace OSL_Overlay.Features.GameHistory
{
    /// <summary>
    /// Registration of the game history feature.
    /// </summary>
    public static class GameHistoryServices
    {
        public const string HistoryFile = "./ConfigFiles/GameHistory.json";

        public static IServiceCollection AddGameHistory(this IServiceCollection services)
        {
            services.AddSingleton(_ => new GameHistoryService(HistoryFile));
            return services;
        }
    }
}
