using AgenticOrchestrator.Workflow;

namespace AgenticOrchestrator.Workflow.Tests;

// Hand-written test doubles (no mocking library): each spy agent records its call
// in a shared log, keeps the input it received and the output it produced,
// and can be configured to throw an exception.
public sealed class CallLog
{
    private readonly List<string> _calls = [];

    public IReadOnlyList<string> Calls => _calls;

    public void Record(string agent) => _calls.Add(agent);
}

public sealed class SpyAnalystAgent(CallLog log, Exception? failWith = null) : IAnalystAgent
{
    public Ticket? ReceivedTicket { get; private set; }
    public AnalysisResult? Produced { get; private set; }

    public Task<AnalysisResult> AnalyzeAsync(Ticket ticket)
    {
        log.Record("analyst");
        ReceivedTicket = ticket;
        if (failWith is not null) throw failWith;

        Produced = new AnalysisResult($"analysis:{ticket.Id}", ["question?"], ticket);
        return Task.FromResult(Produced);
    }
}

public sealed class SpyPlannerAgent(CallLog log, Exception? failWith = null) : IPlannerAgent
{
    public AnalysisResult? ReceivedAnalysis { get; private set; }
    public Plan? Produced { get; private set; }

    public Task<Plan> CreatePlanAsync(AnalysisResult analysis)
    {
        log.Record("planner");
        ReceivedAnalysis = analysis;
        if (failWith is not null) throw failWith;

        Produced = new Plan([$"plan:{analysis.Summary}"], analysis.Ticket);
        return Task.FromResult(Produced);
    }
}

public sealed class SpyDeveloperAgent(CallLog log, Exception? failWith = null) : IDeveloperAgent
{
    public Plan? ReceivedPlan { get; private set; }
    public ImplementationResult? Produced { get; private set; }

    public Task<ImplementationResult> ImplementAsync(Plan plan)
    {
        log.Record("developer");
        ReceivedPlan = plan;
        if (failWith is not null) throw failWith;

        Produced = new ImplementationResult($"impl:{plan.Steps[0]}", ["src/Fichier.cs"], plan.Ticket);
        return Task.FromResult(Produced);
    }
}

public sealed class SpyReviewerAgent(CallLog log, Exception? failWith = null) : IReviewerAgent
{
    public ImplementationResult? ReceivedImplementation { get; private set; }
    public ReviewResult? Produced { get; private set; }

    public Task<ReviewResult> ReviewAsync(ImplementationResult implementation)
    {
        log.Record("reviewer");
        ReceivedImplementation = implementation;
        if (failWith is not null) throw failWith;

        Produced = new ReviewResult("Approved", $"review:{implementation.Summary}");
        return Task.FromResult(Produced);
    }
}

public static class SampleTickets
{
    public static Ticket Create(string id = "TICKET-42") => new(
        id,
        "Add a logout button",
        "Users must be able to log out from the navigation bar.",
        ["The button is visible once logged in.", "Clicking it redirects to the login page."]);
}
