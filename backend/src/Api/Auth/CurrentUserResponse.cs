namespace Api.Auth;

/// <summary>
/// Response of GET /api/auth/me: the signed-in user, as seen by the frontend.
/// The GitHub access token is never included: it stays on the server.
/// </summary>
public sealed record CurrentUserResponse(
    string Id,
    string Login,
    string? Name,
    string? AvatarUrl);