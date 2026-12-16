using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Api.GitHub;

public sealed class GitHubTicketService(
    HttpClient httpClient,
    ILogger<GitHubTicketService> logger)
{
    private const int GitHubPageSize = 100;

    public async Task<GitHubTicketPage> GetOpenTicketsAsync(
        string accessToken,
        string owner,
        string repository,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var offset = (long)(page - 1) * pageSize;
        long matchingTicketIndex = 0;
        var items = new List<GitHubTicket>(pageSize);

        // GitHub's issues API also returns pull requests, so filter them before paging the results.
        // Fetching successive API pages lets us fill a UI page without counting pull requests.
        for (var upstreamPage = 1; ; upstreamPage++)
        {
            var path = $"repos/{Uri.EscapeDataString(owner)}/{Uri.EscapeDataString(repository)}" +
                $"/issues?state=open&per_page={GitHubPageSize}&page={upstreamPage}";
            var issues = await GetAsync<List<GitHubIssueResponse>>(path, accessToken, cancellationToken);

            foreach (var issue in issues)
            {
                if (IsPullRequest(issue))
                {
                    continue;
                }

                if (matchingTicketIndex >= offset)
                {
                    if (items.Count == pageSize)
                    {
                        return new GitHubTicketPage(items, page, pageSize, HasNextPage: true);
                    }

                    items.Add(ToTicket(issue));
                }

                matchingTicketIndex++;
            }

            if (issues.Count < GitHubPageSize)
            {
                return new GitHubTicketPage(items, page, pageSize, HasNextPage: false);
            }
        }
    }

    public async Task<GitHubTicket?> GetOpenTicketAsync(
        string accessToken,
        string owner,
        string repository,
        int number,
        CancellationToken cancellationToken)
    {
        var path = $"repos/{Uri.EscapeDataString(owner)}/{Uri.EscapeDataString(repository)}" +
            $"/issues/{number}";
        var issue = await GetAsync<GitHubIssueResponse>(path, accessToken, cancellationToken);

        // The issue endpoint also accepts pull request numbers; they are outside this feature.
        return IsPullRequest(issue) || !string.Equals(issue.State, "open", StringComparison.OrdinalIgnoreCase)
            ? null
            : ToTicket(issue);
    }

    private async Task<TResponse> GetAsync<TResponse>(
        string path,
        string accessToken,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using var response = await httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            logger.LogWarning("GitHub API returned {StatusCode} for {Path}", (int)response.StatusCode, path);
            throw new GitHubApiException(response.StatusCode);
        }

        return await response.Content.ReadFromJsonAsync<TResponse>(cancellationToken: cancellationToken)
            ?? throw new GitHubApiException(HttpStatusCode.BadGateway);
    }

    private static bool IsPullRequest(GitHubIssueResponse issue) =>
        issue.PullRequest.HasValue
        && issue.PullRequest.Value.ValueKind is not JsonValueKind.Null and not JsonValueKind.Undefined;

    private static GitHubTicket ToTicket(GitHubIssueResponse issue) => new(
        issue.Id,
        issue.Number,
        issue.Title,
        issue.Body,
        issue.Labels?.Select(label => label.Name).ToArray() ?? Array.Empty<string>(),
        issue.Assignees?.Select(assignee => assignee.Login).ToArray() ?? Array.Empty<string>(),
        issue.State,
        issue.HtmlUrl);

    private sealed record GitHubIssueResponse(
        [property: JsonPropertyName("id")] long Id,
        [property: JsonPropertyName("number")] int Number,
        [property: JsonPropertyName("title")] string Title,
        [property: JsonPropertyName("body")] string? Body,
        [property: JsonPropertyName("labels")] IReadOnlyList<GitHubLabelResponse>? Labels,
        [property: JsonPropertyName("assignees")] IReadOnlyList<GitHubUserResponse>? Assignees,
        [property: JsonPropertyName("state")] string State,
        [property: JsonPropertyName("html_url")] string HtmlUrl,
        [property: JsonPropertyName("pull_request")] JsonElement? PullRequest);

    private sealed record GitHubLabelResponse(
        [property: JsonPropertyName("name")] string Name);

    private sealed record GitHubUserResponse(
        [property: JsonPropertyName("login")] string Login);
}
