using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using MudBlazor.Services;
using OSL_CDragon;
using OSL_Overlay.Components;
using OSL_Overlay.Features;
using OSL_Overlay.Features.ChampSelect;
using OSL_Overlay.Features.EndGame;
using OSL_Overlay.Features.Fearless;
using OSL_Overlay.Features.GameHistory;
using OSL_Overlay.GameFlow.Rune;
using OSL_Overlay.Infrastructure.Assets;
using OSL_Overlay.Infrastructure.Server;
using OSL_UI.Images;
using OSL_Utils;
using OSL_Utils.Version;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Add MudBlazor services
builder.Services.AddMudServices();

// Configure logging level from appsettings.json
Logger.LogLevel = builder.Configuration
    .GetValue("Logger:LogLevel", LoggingLevel.DEBUG);

// Connection to OSL-Server and its message handlers (connected when the application starts)
builder.Services.AddServerConnection();

// Initialize CDragon: the assets already on disk are served immediately,
// the missing ones are downloaded in the background (see AssetUpdateService)
var cdragon = new CDragon();
cdragon.LoadFromDisk();

// Register CDragon as a singleton service
builder.Services.AddSingleton(cdragon);
builder.Services.AddHostedService<AssetUpdateService>();
// Images chosen in the pages (teams, backgrounds): saved in wwwroot so that the overlays can show them
builder.Services.AddSingleton<IImageStore>(sp => new ImageStore(sp.GetRequiredService<IWebHostEnvironment>().WebRootPath));
builder.Services.AddHostedService<TempCleanupService>();

// Teams, best of, patch, phase and VS (what the staff enters for the series)
builder.Services.AddMatchInfo();

// Game history (ids of the games received or entered, kept in a file)
builder.Services.AddGameHistory();

// Fearless
builder.Services.AddFearless();

// Champ Select
builder.Services.AddChampSelect();

// EndGame
builder.Services.AddEndGame();

// Runes
builder.Services.AddSingleton<RuneState>();
builder.Services.AddSingleton<RuneView1State>();

// Version
var versionPath = "./version.json";
var version = VersionService.GetVersion(versionPath);
builder.Services.AddSingleton(new VersionInfo { Version = version });

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

//app.UseHttpsRedirection();

app.UseAntiforgery();

app.UseStaticFiles();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Load the states
using (var scope = app.Services.CreateScope())
{
    var runeState = scope.ServiceProvider.GetRequiredService<RuneState>();
    var runeView1State = scope.ServiceProvider.GetRequiredService<RuneView1State>();
}

await app.StartAsync();

var openBrowser = builder.Configuration.GetValue<bool>("OpenBrowserOnStartup");
if (openBrowser)
{
    app.Lifetime.ApplicationStarted.Register(() =>
    {
        var addressesFeature = app.Services
            .GetRequiredService<IServer>()
            .Features
            .Get<IServerAddressesFeature>();

        var listeningAddress = addressesFeature?.Addresses.FirstOrDefault();
        if (listeningAddress is null)
        {
            return;
        }

        var uri = new Uri(listeningAddress);

        // Replace "localhost"/"0.0.0.0" by the LAN IP if available.
        var ip = NetworkUtils.GetPreferredIPv4Address();
        var targetUrl = ip is not null
            ? $"{uri.Scheme}://{ip}:{uri.Port}"
            : listeningAddress;

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = targetUrl,
                UseShellExecute = true
            });
        }
        catch
        {
            // Deliberately Silent: The Browser Failed to Open
            // must never prevent the application from starting.
        }
    });
}

await app.WaitForShutdownAsync();
