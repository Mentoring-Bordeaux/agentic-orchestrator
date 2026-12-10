namespace AgenticOrchestrator.Workflow;

// Interfaces des agents (issue #24, sans LLM) : chaîne
// Ticket -> AnalysisResult -> Plan -> ImplementationResult -> ReviewResult.
public interface IAnalystAgent
{
    Task<AnalysisResult> AnalyzeAsync(Ticket ticket);
}

public interface IPlannerAgent
{
    Task<Plan> CreatePlanAsync(AnalysisResult analysis);
}

public interface IDeveloperAgent
{
    Task<ImplementationResult> ImplementAsync(Plan plan);
}

public interface IReviewerAgent
{
    Task<ReviewResult> ReviewAsync(ImplementationResult implementation);
}

public interface ITicketWorkflow
{
    Task<WorkflowResult> RunAsync(Ticket ticket);
}
