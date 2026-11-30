namespace AgenticOrchestrator.Workflow.ConsoleRunner.Temporary;

// Provisional orchestration until issue #26 supplies the production workflow.
public sealed class SequentialWorkflow(
    IAnalysisAgent analysisAgent,
    IPlanningAgent planningAgent,
    IImplementationAgent implementationAgent,
    IReviewAgent reviewAgent) : ITicketWorkflow
{
    public async Task<WorkflowResult> RunAsync(Ticket ticket)
    {
        var analysis = await analysisAgent.AnalyzeAsync(ticket);
        var plan = await planningAgent.CreatePlanAsync(ticket, analysis);
        var implementation = await implementationAgent.ImplementAsync(ticket, plan);
        var review = await reviewAgent.ReviewAsync(ticket, implementation);

        return new WorkflowResult(analysis, plan, implementation, review);
    }
}
