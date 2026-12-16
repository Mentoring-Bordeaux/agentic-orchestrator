using AgenticOrchestrator.Workflow;

namespace Api.Workflow;

public static class WorkflowEndpoints
{
    public static IServiceCollection AddWorkflow(this IServiceCollection services)
    {
        services.AddSingleton<IAnalystAgent, FakeAnalystAgent>();
        services.AddSingleton<IPlannerAgent, FakePlannerAgent>();
        services.AddSingleton<IDeveloperAgent, FakeDeveloperAgent>();
        services.AddSingleton<IReviewerAgent, FakeReviewerAgent>();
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

            // Le formulaire /tickets n'envoie pas d'Id : l'API en génère un.
            var id = string.IsNullOrWhiteSpace(request.Id)
                ? $"TICKET-{Guid.NewGuid():N}"[..12]
                : request.Id.Trim();

            var ticket = new Ticket(
                id,
                request.Title.Trim(),
                request.Description?.Trim() ?? string.Empty,
                request.AcceptanceCriteria ?? []);

            var result = await workflow.RunAsync(ticket);
            return Results.Ok(result);
        })
        .WithName("RunTicketWorkflow")
        .WithTags("Workflow")
        .RequireAuthorization();

        return endpoints;
    }
}
