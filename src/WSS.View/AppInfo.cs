namespace WSS.View;

/// <summary>Static metadata shown on the welcome banner.</summary>
public sealed record AppInfo(
    string Name,
    string Version,
    DateOnly CreatedOn,
    string DeveloperName,
    string DeveloperEmail);
