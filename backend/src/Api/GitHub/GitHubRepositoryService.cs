using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Memory;

namespace Api.GitHub;

public sealed class GitHubRepositoryService(
    HttpClient httpClient,
    ILogger<GitHubRepositoryService> logger,
    IMemoryCache cache)
{
    private const int GitHubPageSize = 100;
    private static readonly TimeSpan RepositoryCacheLifetime = TimeSpan.FromMinutes(2);

    public async Task<GitHubRepositoryPage> GetRepositoriesAsync(
        string accessToken,
        string userId,
        int page,
        int pageSize,
        string? search,
        CancellationToken cancellationToken)
    {
        // Cache the full authorized-repository list per user; apply search and UI pagination below.
        var cacheKey = $"github-repositories:{userId}";
        var allRepositories = await cache.GetOrCreateAsync<IReadOnlyList<GitHubRepository>>(cacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = RepositoryCacheLifetime;
            return await FetchAllRepositoriesAsync(accessToken, cancellationToken);
        }) ?? Array.Empty<GitHubRepository>();

        // Search is applied to the complete authorized list before returning the requested page.
        if (!string.IsNullOrWhiteSpace(search))
        {
            allRepositories = allRepositories
                .Where(repository => repository.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || repository.FullName.Contains(search, StringComparison.OrdinalIgnoreCase))
                .ToArray();
        }

        var totalCount = allRepositories.Count;
        var offset = (long)(page - 1) * pageSize;
        GitHubRepository[] items = offset >= totalCount
            ? Array.Empty<GitHubRepository>()
            : allRepositories.Skip((int)offset).Take(pageSize).ToArray();

        return new GitHubRepositoryPage(
            items,
            page,
            pageSize,
            totalCount,
            offset + items.Length < totalCount);
    }

    private async Task<IReadOnlyList<GitHubRepository>> FetchAllRepositoriesAsync(
        string accessToken,
        CancellationToken cancellationToken)
    {
        // A user access token can see only installations the user is allowed to access.
        var installations = await GetAllPagesAsync<InstallationPage, Installation>(
            "user/installations",
            result => result.Installations,
            accessToken,
            cancellationToken);

        // The repository endpoint is scoped to an installation and the current user.
        // De-duplicate because a repository can be reachable through more than one installation.
        var repositoriesById = new Dictionary<long, GitHubRepository>();
        foreach (var installation in installations)
        {
            var repositories = await GetAllPagesAsync<RepositoryPageResponse, RepositoryResponse>(
                $"user/installations/{installation.Id}/repositories",
                result => result.Repositories,
                accessToken,
                cancellationToken);

            foreach (var repository in repositories)
            {
                repositoriesById.TryAdd(repository.Id, new GitHubRepository(
                    repository.Id,
                    repository.Name,
                    repository.FullName,
                    repository.Description,
                    repository.Visibility ?? (repository.Private ? "private" : "public"),
                    repository.HtmlUrl));
            }
        }

        return repositoriesById.Values
            .OrderBy(repository => repository.FullName, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private async Task<IReadOnlyList<TItem>> GetAllPagesAsync<TResponse, TItem>(
        string endpoint,
        Func<TResponse, IReadOnlyList<TItem>> selectItems,
        string accessToken,
        CancellationToken cancellationToken)
    {
        var results = new List<TItem>();

        // GitHub returns at most 100 items per request; continue until the last partial page.
        for (var upstreamPage = 1; ; upstreamPage++)
        {
            var separator = endpoint.Contains('?') ? '&' : '?';
            var response = await GetAsync<TResponse>(
                $"{endpoint}{separator}per_page={GitHubPageSize}&page={upstreamPage}",
                accessToken,
                cancellationToken);
            var items = selectItems(response);
            results.AddRange(items);

            if (items.Count < GitHubPageSize)
            {
                return results;
            }
        }
    }

    private async Task<TResponse> GetAsync<TResponse>(
        string path,
        string accessToken,
        CancellationToken cancellationToken)
    {
        // GitHub expects the signed-in user's access token as a Bearer token.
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

    private sealed record InstallationPage(
        [property: JsonPropertyName("installations")] IReadOnlyList<Installation> Installations);

    private sealed record Installation(
        [property: JsonPropertyName("id")] long Id);

    private sealed record RepositoryPageResponse(
        [property: JsonPropertyName("repositories")] IReadOnlyList<RepositoryResponse> Repositories);

    private sealed record RepositoryResponse(
        [property: JsonPropertyName("id")] long Id,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("full_name")] string FullName,
        [property: JsonPropertyName("description")] string? Description,
        [property: JsonPropertyName("visibility")] string? Visibility,
        [property: JsonPropertyName("private")] bool Private,
        [property: JsonPropertyName("html_url")] string HtmlUrl);
}

public sealed class GitHubApiException(HttpStatusCode statusCode) : Exception
{
    public HttpStatusCode StatusCode { get; } = statusCode;
}
