using Microsoft.AspNetCore.Authentication;

namespace Api.GitHub;

public static class GitHubRepositoryEndpoints
{
    public static IServiceCollection AddGitHubRepositoryServices(this IServiceCollection services)
    {
        services.AddMemoryCache();
        // Use GitHub's REST API for repository and installation requests.
        services.AddHttpClient<GitHubRepositoryService>(client =>
        {
            client.BaseAddress = new Uri("https://api.github.com/");
            client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Agentic-Orchestrator");
            client.DefaultRequestHeaders.Add("X-GitHub-Api-Version", "2026-03-10");
        });

        return services;
    }

    public static IEndpointRouteBuilder MapGitHubRepositoryEndpoints(this IEndpointRouteBuilder endpoints)
    {
        // Returns repositories available through installations the signed-in user can access.
        endpoints.MapGet("/api/github/repositories", async (
            int? page,
            int? pageSize,
            string? search,
            HttpContext httpContext,
            GitHubRepositoryService repositoryService,
            ILoggerFactory loggerFactory,
            CancellationToken cancellationToken) =>
        {
            var requestedPage = page ?? 1;
            var requestedPageSize = pageSize ?? 20;
            // Reject invalid pagination values before making requests to GitHub.
            if (requestedPage < 1 || requestedPageSize < 1 || requestedPageSize > 100)
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["pagination"] = ["page doit être supérieur à 0 et pageSize doit être compris entre 1 et 100."]
                });
            }

            // Reuse the token saved during GitHub sign-in; the caller does not supply a token.
            var accessToken = await httpContext.GetTokenAsync("access_token");
            var userId = httpContext.User.FindFirst(Api.Auth.GitHubClaimTypes.Id)?.Value;
            if (string.IsNullOrWhiteSpace(accessToken) || string.IsNullOrWhiteSpace(userId))
            {
                return Results.Unauthorized();
            }

            try
            {
                var result = await repositoryService.GetRepositoriesAsync(
                    accessToken,
                    userId,
                    requestedPage,
                    requestedPageSize,
                    search,
                    cancellationToken);
                return Results.Ok(result);
            }
            catch (GitHubApiException exception)
            {
                loggerFactory.CreateLogger("GitHubRepositories").LogWarning(
                    exception,
                    "Unable to retrieve repositories from GitHub (status {StatusCode})",
                    (int)exception.StatusCode);
                return Results.Problem(
                    statusCode: StatusCodes.Status502BadGateway,
                    title: "Impossible de récupérer les dépôts GitHub pour le moment.");
            }
            catch (HttpRequestException exception)
            {
                loggerFactory.CreateLogger("GitHubRepositories").LogWarning(
                    exception,
                    "Unable to reach the GitHub API");
                return Results.Problem(
                    statusCode: StatusCodes.Status502BadGateway,
                    title: "Impossible de joindre GitHub pour le moment.");
            }
        })
        // Require the session cookie so each request uses the signed-in user's GitHub access.
        .RequireAuthorization()
        .WithName("GetGitHubRepositories")
        .WithTags("GitHub");

        return endpoints;
    }
}
