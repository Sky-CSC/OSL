using OSL_Overlay.Features.Fearless.Data;
using OSL_Overlay.Features.Fearless.Style;
using OSL_Overlay.Infrastructure.Server;
using OSL_Overlay.Infrastructure.Styles;

namespace OSL_Overlay.Features.Fearless
{
    /// <summary>
    /// Registration of the Fearless feature.
    /// </summary>
    public static class FearlessServices
    {
        public const string View1StyleFile = "wwwroot/styles/fearless/view1/default.json";
        public const string View2StyleFile = "wwwroot/styles/fearless/view2/default.json";

        public static IServiceCollection AddFearless(this IServiceCollection services)
        {
            services.AddSingleton<FearlessDataService>();
            services.AddSingleton<IMessageHandler, FearlessMatchHandler>();
            services.AddStyleStore<FearlessView1Style>(View1StyleFile);
            services.AddStyleStore<FearlessView2Style>(View2StyleFile, FearlessView2Style.Parse);
            return services;
        }
    }
}
