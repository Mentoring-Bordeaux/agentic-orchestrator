namespace Api.Workflow;

// Provisional API contracts for issue #25. They can be replaced by the shared
// contracts introduced in issue #24 without changing the frontend payload.
public sealed record WorkflowTicketRequest(
    string? Title,
    string? Description,
    IReadOnlyList<string>? AcceptanceCriteria);

public sealed record Ticket(
    string Title,
    string Description,
    IReadOnlyList<string> AcceptanceCriteria);

public sealed record AnalysisResult(string Summary, IReadOnlyList<string> Questions);

public sealed record PlanResult(IReadOnlyList<string> Steps);

public sealed record ImplementationResult(string Summary, IReadOnlyList<string> FilesChanged);

public sealed record ReviewResult(string Verdict, string Summary);

public sealed record WorkflowResult(
    AnalysisResult Analysis,
    PlanResult Plan,
    ImplementationResult Implementation,
    ReviewResult Review);

public interface IAnalysisAgent
{
    Task<AnalysisResult> AnalyzeAsync(Ticket ticket);
}

public interface IPlanningAgent
{
    Task<PlanResult> CreatePlanAsync(Ticket ticket, AnalysisResult analysis);
}

public interface IImplementationAgent
{
    Task<ImplementationResult> ImplementAsync(Ticket ticket, PlanResult plan);
}

public interface IReviewAgent
{
    Task<ReviewResult> ReviewAsync(Ticket ticket, ImplementationResult implementation);
}

public interface ITicketWorkflow
{
    Task<WorkflowResult> RunAsync(Ticket ticket);
}
