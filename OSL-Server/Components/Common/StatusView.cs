using MudBlazor;
using OSL_Server.Services;
using OSL_Server.WebSocketServer;

namespace OSL_Server.Components.Common;

/// <summary>
/// Icon, color and text used to display the state of the services (shared by the layout and the pages).
/// </summary>
public static class StatusView
{
    // ---------------- WebSocket server ----------------
    public static string WebSocketIcon(WebSocketServerState state) => state switch
    {
        WebSocketServerState.Running => Icons.Material.Filled.CloudDone,
        WebSocketServerState.Starting => Icons.Material.Filled.Sync,
        WebSocketServerState.Restarting => Icons.Material.Filled.Autorenew,
        WebSocketServerState.Stopping => Icons.Material.Filled.SyncDisabled,
        WebSocketServerState.Stopped => Icons.Material.Filled.CloudOff,
        WebSocketServerState.Faulted => Icons.Material.Filled.ErrorOutline,
        _ => Icons.Material.Filled.Help
    };

    public static Color WebSocketColor(WebSocketServerState state) => state switch
    {
        WebSocketServerState.Running => Color.Success,
        WebSocketServerState.Starting => Color.Info,
        WebSocketServerState.Restarting => Color.Warning,
        WebSocketServerState.Stopping => Color.Warning,
        WebSocketServerState.Stopped => Color.Error,
        WebSocketServerState.Faulted => Color.Error,
        _ => Color.Default
    };

    public static Severity WebSocketSeverity(WebSocketServerState state) => state switch
    {
        WebSocketServerState.Running => Severity.Success,
        WebSocketServerState.Starting => Severity.Info,
        WebSocketServerState.Restarting => Severity.Warning,
        WebSocketServerState.Stopping => Severity.Warning,
        _ => Severity.Error
    };

    public static string WebSocketText(WebSocketServerState state) => state switch
    {
        WebSocketServerState.Running => "Running",
        WebSocketServerState.Starting => "Starting",
        WebSocketServerState.Restarting => "Restarting",
        WebSocketServerState.Stopping => "Stopping",
        WebSocketServerState.Stopped => "Stopped",
        WebSocketServerState.Faulted => "Error",
        _ => "Unknown"
    };

    // ---------------- League Client ----------------
    public static string LeagueClientIcon(bool isRunning) => isRunning
        ? Icons.Material.Filled.PlayCircle
        : Icons.Material.Filled.StopCircle;

    public static Color LeagueClientColor(bool isRunning) => isRunning ? Color.Success : Color.Error;

    public static string LeagueClientText(bool isRunning) => isRunning ? "Running" : "Stopped";

    // ---------------- Riot API key ----------------
    public static string RiotKeyIcon(RiotApiKeyStatus status) => status switch
    {
        RiotApiKeyStatus.Valid => Icons.Material.Filled.CheckCircle,
        RiotApiKeyStatus.Invalid => Icons.Material.Filled.Cancel,
        _ => Icons.Material.Filled.HelpOutline
    };

    public static Color RiotKeyColor(RiotApiKeyStatus status) => status switch
    {
        RiotApiKeyStatus.Valid => Color.Success,
        RiotApiKeyStatus.Invalid => Color.Error,
        _ => Color.Warning
    };

    public static string RiotKeyText(RiotApiKeyStatus status) => status switch
    {
        RiotApiKeyStatus.Valid => "Key valid",
        RiotApiKeyStatus.Invalid => "Key not valid",
        _ => "Key not tested"
    };
}
