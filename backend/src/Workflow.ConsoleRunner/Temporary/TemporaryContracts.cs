namespace AgenticOrchestrator.Workflow.ConsoleRunner.Temporary;

// Provisional contracts used only until issue #24 provides the shared Workflow project.
public sealed record Ticket
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyList<string> AcceptanceCriteria { get; init; }
}

public sealed record AnalysisResult(string Summary, IReadOnlyList<string> Questions);

public sealed record Plan(IReadOnlyList<string> Steps);

public sealed record ImplementationResult(string Summary, IReadOnlyList<string> FilesChanged);

public sealed record ReviewResult(string Verdict, string Summary);

public sealed record WorkflowResult(
    AnalysisResult Analysis,
    Plan Plan,
    ImplementationResult Implementation,
    ReviewResult Review);

public interface IAnalysisAgent
{
    Task<AnalysisResult> AnalyzeAsync(Ticket ticket);
}

public interface IPlanningAgent
{
    Task<Plan> CreatePlanAsync(Ticket ticket, AnalysisResult analysis);
}

public interface IImplementationAgent
{
    Task<ImplementationResult> ImplementAsync(Ticket ticket, Plan plan);
}

public interface IReviewAgent
{
    Task<ReviewResult> ReviewAsync(Ticket ticket, ImplementationResult implementation);
}

public interface ITicketWorkflow
{
    Task<WorkflowResult> RunAsync(Ticket ticket);
}
