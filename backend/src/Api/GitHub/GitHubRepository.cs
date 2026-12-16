namespace Api.GitHub;

/// <summary>Repository fields the frontend needs to display and select a GitHub repository.</summary>
public sealed record GitHubRepository(
    long Id,
    string Name,
    string FullName,
    string? Description,
    string Visibility,
    string HtmlUrl);

/// <summary>A page of repositories, with enough information for the UI to request the next page.</summary>
public sealed record GitHubRepositoryPage(
    IReadOnlyList<GitHubRepository> Items,
    int Page,
    int PageSize,
    int TotalCount,
    bool HasNextPage);
