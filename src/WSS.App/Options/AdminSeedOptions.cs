namespace WSS.App.Options;

/// <summary>Bound from the "AdminSeed" section of appsettings.json — never hardcoded.</summary>
public sealed class AdminSeedOptions
{
    public const string SectionName = "AdminSeed";

    public string Username { get; set; } = "admin";
    public string Password { get; set; } = string.Empty;
}
