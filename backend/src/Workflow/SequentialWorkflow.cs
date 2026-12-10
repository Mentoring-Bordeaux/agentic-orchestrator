namespace AgenticOrchestrator.Workflow;

// Enchaînement séquentiel requis par l'issue #26 : analyst -> planner -> developer -> reviewer,
// chaque étape recevant la sortie de l'étape précédente.
public sealed class SequentialWorkflow(
    IAnalystAgent analystAgent,
    IPlannerAgent plannerAgent,
    IDeveloperAgent developerAgent,
    IReviewerAgent reviewerAgent) : ITicketWorkflow
{
    public async Task<WorkflowResult> RunAsync(Ticket ticket)
    {
        var analysis = await analystAgent.AnalyzeAsync(ticket);
        var plan = await plannerAgent.CreatePlanAsync(analysis);
        var implementation = await developerAgent.ImplementAsync(plan);
        var review = await reviewerAgent.ReviewAsync(implementation);

        return new WorkflowResult(analysis, plan, implementation, review);
    }
}
