using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using MudBlazor.Services;
using OSL_Server.Components;
using OSL_Server.Schema;
using OSL_Server.Services;
using OSL_Server.WebSocketServer;
using OSL_Server.WebSocketServer.Handlers;
using OSL_Utils;
using OSL_Utils.Version;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Add MudBlazor services
builder.Services.AddMudServices();

Logger.LogLevel = builder.Configuration
    .GetValue("Logger:LogLevel", LoggingLevel.DEBUG);

// Configure LeagueClientConfig from appsettings.json
builder.Services.Configure<LeagueClientConfig>(
    builder.Configuration.GetSection("LeagueClientConfig"));

// The Riot API key (kept in its file)
builder.Services.AddSingleton<RiotApiKeyStore>();
// What the pages show about the League Client and the Riot API (written by the LeagueClient service)
builder.Services.AddSingleton<LeagueClientState>();

// Shares the Riot API (created by the LeagueClient) with the message handlers
builder.Services.AddSingleton<RiotApiAccessor>();

// The LeagueClient service monitors the League Client; the pages read LeagueClientState and never use the service itself
builder.Services.AddHostedService<LeagueClient>();

// Register the WebSocketServer as a singleton service
builder.Services.AddSingleton<WebSocketServer>();
// Starts and stops with the application (a failure to start is reported in WebSocketServer.State, it does not stop the application)
builder.Services.AddHostedService(sp => sp.GetRequiredService<WebSocketServer>());

// Handler
builder.Services.AddSingleton<IMessageHandler, TerminatorHandler>();
builder.Services.AddSingleton<IMessageHandler, FearlessGameMatchHandler>();
builder.Services.AddSingleton<IMessageHandler, EndGameMatchHandler>();
builder.Services.AddSingleton<IMessageHandler, EndGameTimelineHandler>();
builder.Services.AddSingleton<IMessageHandler, SpectatorCurentGameInfoByRiotId>();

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
