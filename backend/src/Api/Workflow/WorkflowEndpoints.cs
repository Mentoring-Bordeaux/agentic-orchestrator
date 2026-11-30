namespace Api.Workflow;

public static class WorkflowEndpoints
{
    public static IServiceCollection AddWorkflow(this IServiceCollection services)
    {
        services.AddSingleton<IAnalysisAgent, FakeAnalysisAgent>();
        services.AddSingleton<IPlanningAgent, FakePlanningAgent>();
        services.AddSingleton<IImplementationAgent, FakeImplementationAgent>();
        services.AddSingleton<IReviewAgent, FakeReviewAgent>();
        services.AddSingleton<ITicketWorkflow, SequentialWorkflow>();

        return services;
    }

    public static IEndpointRouteBuilder MapWorkflowEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/workflow/run", async (WorkflowTicketRequest request, ITicketWorkflow workflow) =>
        {
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["title"] = ["Le titre du ticket est obligatoire."]
                });
            }

            var ticket = new Ticket(
                request.Title.Trim(),
                request.Description?.Trim() ?? string.Empty,
                request.AcceptanceCriteria ?? []);

            var result = await workflow.RunAsync(ticket);
            return Results.Ok(result);
        })
        .WithName("RunTicketWorkflow")
        .WithTags("Workflow");

        return endpoints;
    }
}
