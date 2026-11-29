using OSL_Overlay.Infrastructure.Server.Handlers;

namespace OSL_Overlay.Infrastructure.Server
{
    /// <summary>
    /// Registration of the connection to OSL-Server and of the handlers that do not belong to a feature yet.
    /// A handler moves to its feature (and is registered by the AddXxx() of the feature) when the feature is reorganized.
    /// </summary>
    public static class ServerServices
    {
        public static IServiceCollection AddServerConnection(this IServiceCollection services)
        {
            services.AddSingleton<WebSocketClient>();
            services.AddHostedService<ServerConnectionService>();

            services.AddSingleton<IMessageHandler, RegionLocaleHandler>();
            services.AddSingleton<IMessageHandler, EndGameHandler>();
            services.AddSingleton<IMessageHandler, RuneSpectatorCurentGameInfoByRiotId>();
            return services;
        }
    }
}
