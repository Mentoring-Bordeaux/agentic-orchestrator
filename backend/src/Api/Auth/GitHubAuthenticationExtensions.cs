using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;

namespace Api.Auth;

public static class GitHubAuthenticationExtensions
{
    /// <summary>
    /// Where GitHub sends the browser back after the user approves.
    /// Must match one of the callback URLs declared in the GitHub App.
    /// </summary>
    public const string CallbackPath = "/api/auth/callback";

    /// <summary>Session lifetime = lifetime of the GitHub user access token (8 hours).</summary>
    private static readonly TimeSpan SessionLifetime = TimeSpan.FromHours(8);

    public static WebApplicationBuilder AddGitHubAuthentication(this WebApplicationBuilder builder)
    {
        var settings = builder.Configuration
            .GetSection(GitHubAppSettings.SectionName)
            .Get<GitHubAppSettings>() ?? new GitHubAppSettings();

        // Fail fast with a clear message instead of an obscure error at the first login.
        if (string.IsNullOrWhiteSpace(settings.ClientId) || string.IsNullOrWhiteSpace(settings.ClientSecret))
        {
            throw new InvalidOperationException(
                "GitHub App is not configured. In backend/src/Api, run: " +
                "dotnet user-secrets set \"GitHub:ClientId\" \"...\" and " +
                "dotnet user-secrets set \"GitHub:ClientSecret\" \"...\"");
        }

        // The browser goes through the Nuxt proxy: trust X-Forwarded-Host / X-Forwarded-Proto
        // to know the public address (localhost:3000). By default only localhost callers are trusted.
        builder.Services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedHost | ForwardedHeaders.XForwardedProto;
        });

        builder.Services
            // By default, a user is recognised through the session cookie.
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = "ao.session";
                options.Cookie.HttpOnly = true;                                  // not readable from JavaScript
                options.Cookie.SameSite = SameSiteMode.Lax;                      // not sent on cross-site POSTs
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;  // HTTPS in prod, HTTP locally
                options.ExpireTimeSpan = SessionLifetime;
                options.SlidingExpiration = false;                               // the GitHub token does not slide either

                // This is an API: answer 401/403 instead of redirecting to an HTML login page.
                options.Events.OnRedirectToLogin = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                };
                options.Events.OnRedirectToAccessDenied = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return Task.CompletedTask;
                };
            })
            // The sign-in itself happens on GitHub (OAuth flow).
            .AddGitHub(options =>
            {
                options.ClientId = settings.ClientId;
                options.ClientSecret = settings.ClientSecret;
                options.CallbackPath = CallbackPath;

                // Keep the GitHub token (ghu_...) inside the encrypted cookie: needed for #38 / #39.
                options.SaveTokens = true;

                // GitHub returns "avatar_url" but the package does not keep it by default.
                options.ClaimActions.MapJsonKey(GitHubClaimTypes.AvatarUrl, "avatar_url");

                // Short-lived cookie protecting the flow (tied to the "state" parameter).
                // Lax is enough: coming back from GitHub is a normal top-level GET navigation.
                options.CorrelationCookie.SameSite = SameSiteMode.Lax;
                options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;

                // User clicked "Cancel" on GitHub (or the flow failed): go back to the login page.
                options.Events.OnRemoteFailure = context =>
                {
                    context.Response.Redirect("/login?error=github");
                    context.HandleResponse();
                    return Task.CompletedTask;
                };
            });

        builder.Services.AddAuthorization();

        return builder;
    }
}
