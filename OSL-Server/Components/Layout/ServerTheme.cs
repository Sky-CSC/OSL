using MudBlazor;

namespace OSL_Server.Components.Layout;

/// <summary>
/// MudBlazor theme of OSL-Server (brown identity).
/// </summary>
public static class ServerTheme
{
    /// <summary>Creates the theme used by the main layout.</summary>
    public static MudTheme Create() => new()
    {
        PaletteLight = LightPalette,
        PaletteDark = DarkPalette,
        LayoutProperties = new LayoutProperties
        {
            DrawerWidthLeft = "240px",
            AppbarHeight = "56px"
        }
    };

    private static readonly PaletteLight LightPalette = new()
    {
        Primary = "#8C6A4A",
        PrimaryContrastText = "#FFFFFF",

        Secondary = "#C9A27E",
        SecondaryContrastText = "#2B2118",

        Background = "#F4EFE8",
        Surface = "#FFFDF9",

        AppbarBackground = "#3A2A1F",
        AppbarText = "#F5E6D3",

        DrawerBackground = "#FCF8F3",
        DrawerText = "#4A3728",
        DrawerIcon = "#8C6A4A",

        TextPrimary = "#2E2219",
        TextSecondary = "#6D5745",

        Success = "#6BA368",
        Warning = "#D9A441",
        Error = "#C65B4B",
        Info = "#5B8DB8",

        Divider = "#D8C8B8",

        GrayLight = "#EDE4DA",
        GrayLighter = "#F8F4EF",

        ActionDefault = "#6D5745",
        ActionDisabled = "#B9AA9C",
        ActionDisabledBackground = "#E5DBD0",
    };

    private static readonly PaletteDark DarkPalette = new()
    {
        Primary = "#B88A5A",
        PrimaryContrastText = "#FFFFFF",

        Secondary = "#D6B08A",
        SecondaryContrastText = "#1B140F",

        Background = "#15120F",
        BackgroundGray = "#1D1814",
        Surface = "#241D18",

        AppbarBackground = "rgba(21,18,15,0.95)",
        AppbarText = "#EADBC8",

        DrawerBackground = "#1B1612",
        DrawerText = "#D7C2AA",
        DrawerIcon = "#B88A5A",

        TextPrimary = "#F1E3D2",
        TextSecondary = "#C8B29A",
        TextDisabled = "#7A6A5D",

        ActionDefault = "#D6B08A",
        ActionDisabled = "#6B5B4D",
        ActionDisabledBackground = "#3A2A1F",

        GrayLight = "#332821",
        GrayLighter = "#241D18",

        Info = "#6CA0DC",
        Success = "#81B784",
        Warning = "#E0B45C",
        Error = "#D97B66",

        LinesDefault = "#3B2F27",
        TableLines = "#3B2F27",
        Divider = "#4A3A2F",

        OverlayLight = "rgba(0,0,0,0.7)",
    };
}
