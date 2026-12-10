namespace Api.Auth;

/// <summary>
/// GitHub App settings, bound from the "GitHub" configuration section.
/// Local development: dotnet user-secrets. Production: environment variables / Key Vault.
/// Never put these values in appsettings.json or in the repository.
/// </summary>
public sealed class GitHubAppSettings
{
    public const string SectionName = "GitHub";

    /// <summary>Public identifier of the GitHub App (starts with "Iv").</summary>
    public string ClientId { get; init; } = string.Empty;

    /// <summary>Secret proving to GitHub that the caller really is our backend.</summary>
    public string ClientSecret { get; init; } = string.Empty;
}