namespace OSL_Server.Components.Common;

/// <summary>Title of a Riot platform event in one language.</summary>
public sealed record PlatformEventTitle(string Locale, string Content);

/// <summary>A Riot platform maintenance or incident, ready to be displayed.</summary>
public sealed record PlatformEvent(
    string Status,
    string CreatedAt,
    string UpdatedAt,
    IReadOnlyList<string> Platforms,
    IReadOnlyList<PlatformEventTitle> Titles);
