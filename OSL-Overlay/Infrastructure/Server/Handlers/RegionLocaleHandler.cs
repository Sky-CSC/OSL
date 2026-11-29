using OSL_CDragon;
using OSL_Lcu.Schema.Lcu;
using OSL_Utils;
using OSL_Utils.WebSocket;

namespace OSL_Overlay.Infrastructure.Server.Handlers
{
    /// <summary>
    /// Handles the "regionLocale" message: the language of the League client decides which region of the assets is used.
    /// </summary>
    public sealed class RegionLocaleHandler(CDragon cdragon)
        : JsonMessageHandler<LolPublishingContentPubHubConfig>(MessageTypes.RegionLocale)
    {
        /// <inheritdoc />
        protected override void OnMessage(LolPublishingContentPubHubConfig data)
        {
            string? locale = data.AppContext?.AppLocale;
            if (string.IsNullOrWhiteSpace(locale))
                locale = data.AppContext?.PublishingLocale;

            HandlerLogger.Log(LoggingLevel.INFO, nameof(OnMessage), $"🎯 Region locale received : '{locale}' (current assets region : {cdragon.Region})");

            // Returns immediately: the new catalogs are read in the background by AssetUpdateService.
            cdragon.SetRegion(locale);
        }
    }
}
