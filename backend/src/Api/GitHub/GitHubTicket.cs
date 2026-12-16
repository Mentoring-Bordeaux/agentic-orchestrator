namespace Api.GitHub;

/// <summary>Ticket fields needed by the ticket list and details pages.</summary>
public sealed record GitHubTicket(
    long Id,
    int Number,
    string Title,
    string? Description,
    IReadOnlyList<string> Labels,
    IReadOnlyList<string> Assignees,
    string State,
    string HtmlUrl);

/// <summary>A page of open GitHub issues. Pull requests are excluded.</summary>
public sealed record GitHubTicketPage(
    IReadOnlyList<GitHubTicket> Items,
    int Page,
    int PageSize,
    bool HasNextPage);
