using OSL_Overlay.Features.ChampSelect.Data;
using OSL_Overlay.Features.ChampSelect.Style;
using OSL_Overlay.Infrastructure.Server;
using OSL_Overlay.Infrastructure.Styles;

namespace OSL_Overlay.Features.ChampSelect
{
    /// <summary>
    /// Registration of the champion select feature.
    /// </summary>
    public static class ChampSelectServices
    {
        public const string View1StyleFile = "wwwroot/styles/champselect/view1/default.json";
        public const string View2StyleFile = "wwwroot/styles/champselect/view2/default.json";
        public const string View3StyleFile = "wwwroot/styles/champselect/view3/default.json";

        public static IServiceCollection AddChampSelect(this IServiceCollection services)
        {
            services.AddSingleton<ChampSelectDataService>();
            services.AddSingleton<IMessageHandler, ChampSelectHandler>();
            services.AddStyleStore<ChampSelectView1Style>(View1StyleFile);
            services.AddStyleStore<ChampSelectView2Style>(View2StyleFile);
            services.AddStyleStore<ChampSelectView3Style>(View3StyleFile);
            return services;
        }
    }
}
