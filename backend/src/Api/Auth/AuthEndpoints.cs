using System.Security.Claims;
using AspNet.Security.OAuth.GitHub;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Api.Auth;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var auth = endpoints.MapGroup("/api/auth").WithTags("Auth");

        // Starts the sign-in: redirects the browser to GitHub.
        // /api/auth/callback is handled automatically by the GitHub middleware.
        auth.MapGet("/login", (string? returnUrl) =>
        {
            var properties = new AuthenticationProperties
            {
                RedirectUri = ToSafeLocalUrl(returnUrl)
            };

            return Results.Challenge(properties, [GitHubAuthenticationDefaults.AuthenticationScheme]);
        })
        .WithName("Login");

        // Returns the signed-in user (401 if there is no valid session cookie).
        auth.MapGet("/me", (ClaimsPrincipal user) =>
        {
            var currentUser = new CurrentUserResponse(
                Id: user.FindFirstValue(GitHubClaimTypes.Id) ?? string.Empty,
                Login: user.FindFirstValue(GitHubClaimTypes.Login) ?? string.Empty,
                Name: user.FindFirstValue(GitHubClaimTypes.DisplayName),
                AvatarUrl: user.FindFirstValue(GitHubClaimTypes.AvatarUrl));

            return Results.Ok(currentUser);
        })
        .RequireAuthorization()
        .WithName("GetCurrentUser");

        // Sign-out: removes the session cookie.
        auth.MapPost("/logout", async (HttpContext httpContext) =>
        {
            await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.NoContent();
        })
        .WithName("Logout");

        return endpoints;
    }

    /// <summary>
    /// Only accepts a path of our own site ("/tickets"), never "https://other-site" or "//other-site":
    /// prevents a crafted link from sending the user elsewhere after login (open redirect).
    /// </summary>
    private static string ToSafeLocalUrl(string? returnUrl)
    {
        var isLocal = !string.IsNullOrEmpty(returnUrl)
            && returnUrl.StartsWith('/')
            && !returnUrl.StartsWith("//")
            && !returnUrl.StartsWith("/\\");

        return isLocal ? returnUrl! : "/";
    }
}