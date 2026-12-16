using System.Net;
using Microsoft.AspNetCore.Authentication;

namespace Api.GitHub;

public static class GitHubTicketEndpoints
{
    public static IServiceCollection AddGitHubTicketServices(this IServiceCollection services)
    {
        services.AddHttpClient<GitHubTicketService>(client =>
        {
            client.BaseAddress = new Uri("https://api.github.com/");
            client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Agentic-Orchestrator");
            client.DefaultRequestHeaders.Add("X-GitHub-Api-Version", "2026-03-10");
        });

        return services;
    }

    public static IEndpointRouteBuilder MapGitHubTicketEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/github/repositories/{owner}/{repository}/tickets", async (
            string owner,
            string repository,
            int? page,
            int? pageSize,
            HttpContext httpContext,
            GitHubTicketService ticketService,
            ILoggerFactory loggerFactory,
            CancellationToken cancellationToken) =>
        {
            var requestedPage = page ?? 1;
            var requestedPageSize = pageSize ?? 20;
            if (requestedPage < 1 || requestedPageSize < 1 || requestedPageSize > 100)
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["pagination"] = ["page doit être supérieur à 0 et pageSize doit être compris entre 1 et 100."]
                });
            }

            var accessToken = await httpContext.GetTokenAsync("access_token");
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                return Results.Unauthorized();
            }

            try
            {
                var result = await ticketService.GetOpenTicketsAsync(
                    accessToken,
                    owner,
                    repository,
                    requestedPage,
                    requestedPageSize,
                    cancellationToken);
                return Results.Ok(result);
            }
            catch (GitHubApiException exception) when (exception.StatusCode == HttpStatusCode.NotFound)
            {
                return Results.NotFound();
            }
            catch (GitHubApiException exception)
            {
                loggerFactory.CreateLogger("GitHubTickets").LogWarning(
                    exception,
                    "Unable to retrieve tickets from GitHub (status {StatusCode})",
                    (int)exception.StatusCode);
                return Results.Problem(
                    statusCode: StatusCodes.Status502BadGateway,
                    title: "Impossible de récupérer les tickets GitHub pour le moment.");
            }
            catch (HttpRequestException exception)
            {
                loggerFactory.CreateLogger("GitHubTickets").LogWarning(exception, "Unable to reach the GitHub API");
                return Results.Problem(
                    statusCode: StatusCodes.Status502BadGateway,
                    title: "Impossible de joindre GitHub pour le moment.");
            }
        })
        .RequireAuthorization()
        .WithName("GetGitHubTickets")
        .WithTags("GitHub");

        endpoints.MapGet("/api/github/repositories/{owner}/{repository}/tickets/{number:int}", async (
            string owner,
            string repository,
            int number,
            HttpContext httpContext,
            GitHubTicketService ticketService,
            ILoggerFactory loggerFactory,
            CancellationToken cancellationToken) =>
        {
            if (number < 1)
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["number"] = ["Le numéro du ticket doit être supérieur à 0."]
                });
            }

            var accessToken = await httpContext.GetTokenAsync("access_token");
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                return Results.Unauthorized();
            }

            try
            {
                var ticket = await ticketService.GetOpenTicketAsync(
                    accessToken,
                    owner,
                    repository,
                    number,
                    cancellationToken);
                return ticket is null ? Results.NotFound() : Results.Ok(ticket);
            }
            catch (GitHubApiException exception) when (exception.StatusCode == HttpStatusCode.NotFound)
            {
                return Results.NotFound();
            }
            catch (GitHubApiException exception)
            {
                loggerFactory.CreateLogger("GitHubTickets").LogWarning(
                    exception,
                    "Unable to retrieve ticket {TicketNumber} from GitHub (status {StatusCode})",
                    number,
                    (int)exception.StatusCode);
                return Results.Problem(
                    statusCode: StatusCodes.Status502BadGateway,
                    title: "Impossible de récupérer le ticket GitHub pour le moment.");
            }
            catch (HttpRequestException exception)
            {
                loggerFactory.CreateLogger("GitHubTickets").LogWarning(exception, "Unable to reach the GitHub API");
                return Results.Problem(
                    statusCode: StatusCodes.Status502BadGateway,
                    title: "Impossible de joindre GitHub pour le moment.");
            }
        })
        .RequireAuthorization()
        .WithName("GetGitHubTicket")
        .WithTags("GitHub");

        return endpoints;
    }
}
