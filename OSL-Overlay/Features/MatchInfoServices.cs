using OSL_Overlay.Features.Bo.Data;
using OSL_Overlay.Features.Patch.Data;
using OSL_Overlay.Features.Phase.Data;
using OSL_Overlay.Features.Team.Data;
using OSL_Overlay.Features.Vs.Data;
using OSL_UI.Images;

namespace OSL_Overlay.Features
{
    /// <summary>
    /// Registration of what the staff enters for the series: teams, best of, patch, phase and versus text.
    /// The overlays of the champion select and of the end of game read these services directly.
    /// </summary>
    public static class MatchInfoServices
    {
        public static IServiceCollection AddMatchInfo(this IServiceCollection services)
        {
            services.AddSingleton<TeamDataService>();
            // The teams tell which images they use, so that the cleanup of temp keeps them
            services.AddSingleton<IImageUsageSource>(sp => sp.GetRequiredService<TeamDataService>());
            services.AddSingleton<BoDataService>();
            services.AddSingleton<PatchDataService>();
            services.AddSingleton<PhaseDataService>();
            services.AddSingleton<VsDataService>();
            return services;
        }
    }
}
