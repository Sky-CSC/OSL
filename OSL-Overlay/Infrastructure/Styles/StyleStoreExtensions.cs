namespace OSL_Overlay.Infrastructure.Styles
{
    /// <summary>
    /// Registration of the style stores.
    /// </summary>
    public static class StyleStoreExtensions
    {
        /// <summary>
        /// Register the style store of a view as a singleton and load its default file.
        /// One style class per view: the store is found by the style class.
        /// </summary>
        /// <typeparam name="TStyle">Style class of the view</typeparam>
        /// <param name="services">Services</param>
        /// <param name="defaultFile">Style file used at the start, e.g. "wwwroot/styles/fearless/view2/default.json"</param>
        /// <param name="parse">Optional reader of the file content, for a file written with an older shape</param>
        public static IServiceCollection AddStyleStore<TStyle>(
            this IServiceCollection services,
            string defaultFile,
            Func<string, TStyle?>? parse = null) where TStyle : class, new()
        {
            return services.AddSingleton(_ =>
            {
                var store = new StyleStore<TStyle>(defaultFile, parse);
                store.Load(defaultFile);
                return store;
            });
        }
    }
}
