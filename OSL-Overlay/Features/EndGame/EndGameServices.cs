using OSL_Overlay.Features.EndGame.Data;
using OSL_Overlay.Features.EndGame.Style;
using OSL_Overlay.Infrastructure.Server;
using OSL_Overlay.Infrastructure.Styles;

namespace OSL_Overlay.Features.EndGame
{
    /// <summary>
    /// Registration of the end of game feature.
    /// </summary>
    public static class EndGameServices
    {
        public const string View1StyleFile = "wwwroot/styles/endgame/view1/default.json";
        public const string View2StyleFile = "wwwroot/styles/endgame/view2/default.json";

        public static IServiceCollection AddEndGame(this IServiceCollection services)
        {
            services.AddSingleton<EndGameDataService>();
            services.AddSingleton<IMessageHandler, EndGameMatchHandler>();
            services.AddSingleton<IMessageHandler, EndGameTimelineHandler>();
            services.AddStyleStore<EndGameView1Style>(View1StyleFile);
            services.AddStyleStore<EndGameView2Style>(View2StyleFile);
            return services;
        }
    }
}
