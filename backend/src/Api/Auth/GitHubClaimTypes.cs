using System.Security.Claims;

namespace Api.Auth;

/// <summary>
/// Names of the pieces of information (claims) kept about the signed-in user.
/// They are stored inside the encrypted session cookie.
/// </summary>
public static class GitHubClaimTypes
{
    /// <summary>Numeric GitHub user id (never changes, even if the login does).</summary>
    public const string Id = ClaimTypes.NameIdentifier;

    /// <summary>GitHub login</summary>
    public const string Login = ClaimTypes.Name;

    /// <summary>Display name</summary>
    public const string DisplayName = "urn:github:name";

    /// <summary>Profile picture URL. Mapped by us, see GitHubAuthenticationExtensions.</summary>
    public const string AvatarUrl = "urn:github:avatar_url";
}