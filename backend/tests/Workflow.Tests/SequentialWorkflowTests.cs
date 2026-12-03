using System.Text.Json;
using AgenticOrchestrator.Workflow;

namespace AgenticOrchestrator.Workflow.Tests;

public sealed class SequentialWorkflowTests
{
    private readonly CallLog _log = new();

    private (SequentialWorkflow Workflow, SpyAnalystAgent Analyst, SpyPlannerAgent Planner,
        SpyDeveloperAgent Developer, SpyReviewerAgent Reviewer) CreateSpyWorkflow(
        Exception? plannerFails = null,
        Exception? developerFails = null)
    {
        var analyst = new SpyAnalystAgent(_log);
        var planner = new SpyPlannerAgent(_log, plannerFails);
        var developer = new SpyDeveloperAgent(_log, developerFails);
        var reviewer = new SpyReviewerAgent(_log);
        return (new SequentialWorkflow(analyst, planner, developer, reviewer), analyst, planner, developer, reviewer);
    }

    private static SequentialWorkflow CreateFakeWorkflow() => new(
        new FakeAnalystAgent(),
        new FakePlannerAgent(),
        new FakeDeveloperAgent(),
        new FakeReviewerAgent());

    // --- Happy path with the deterministic fake agents ---

    [Fact]
    public async Task RunAsync_WithFakeAgents_ReturnsCompleteResult()
    {
        var ticket = SampleTickets.Create();

        var result = await CreateFakeWorkflow().RunAsync(ticket);

        Assert.NotNull(result);
        Assert.Equal($"Le ticket demande : {ticket.Title}", result.Analysis.Summary);
        Assert.Empty(result.Analysis.Questions);

        Assert.Equal(4, result.Plan.Steps.Count);
        Assert.All(result.Plan.Steps, step => Assert.False(string.IsNullOrWhiteSpace(step)));

        Assert.Contains(ticket.Title, result.Implementation.Summary);
        Assert.Empty(result.Implementation.FilesChanged);

        // Expected value comes from FakeReviewerAgent (production code, kept as is).
        Assert.Equal("À vérifier", result.Review.Verdict);
        Assert.False(string.IsNullOrWhiteSpace(result.Review.Summary));
    }

    [Fact]
    public async Task RunAsync_WithFakeAgents_IsDeterministic()
    {
        var ticket = SampleTickets.Create();
        var workflow = CreateFakeWorkflow();

        var first = await workflow.RunAsync(ticket);
        var second = await workflow.RunAsync(ticket);

        Assert.Equal(first.Analysis.Summary, second.Analysis.Summary);
        Assert.Equal(first.Plan.Steps, second.Plan.Steps);
        Assert.Equal(first.Implementation.Summary, second.Implementation.Summary);
        Assert.Equal(first.Review, second.Review);
    }

    // --- Strict execution order ---

    [Fact]
    public async Task RunAsync_CallsEachAgentOnceInOrder()
    {
        var (workflow, _, _, _, _) = CreateSpyWorkflow();

        await workflow.RunAsync(SampleTickets.Create());

        Assert.Equal(new[] { "analyst", "planner", "developer", "reviewer" }, _log.Calls);
    }

    // --- Data propagation between steps ---

    [Fact]
    public async Task RunAsync_PassesTicketToAnalyst()
    {
        var (workflow, analyst, _, _, _) = CreateSpyWorkflow();
        var ticket = SampleTickets.Create();

        await workflow.RunAsync(ticket);

        Assert.Same(ticket, analyst.ReceivedTicket);
    }

    [Fact]
    public async Task RunAsync_PassesEachOutputToTheNextStep()
    {
        var (workflow, analyst, planner, developer, reviewer) = CreateSpyWorkflow();

        await workflow.RunAsync(SampleTickets.Create());

        Assert.Same(analyst.Produced, planner.ReceivedAnalysis);
        Assert.Same(planner.Produced, developer.ReceivedPlan);
        Assert.Same(developer.Produced, reviewer.ReceivedImplementation);
    }

    [Fact]
    public async Task RunAsync_ReturnsTheOutputOfEveryStep()
    {
        var (workflow, analyst, planner, developer, reviewer) = CreateSpyWorkflow();

        var result = await workflow.RunAsync(SampleTickets.Create());

        Assert.Same(analyst.Produced, result.Analysis);
        Assert.Same(planner.Produced, result.Plan);
        Assert.Same(developer.Produced, result.Implementation);
        Assert.Same(reviewer.Produced, result.Review);
    }

    [Fact]
    public async Task RunAsync_WithFakeAgents_PropagatesTicketThroughAllSteps()
    {
        var ticket = SampleTickets.Create();

        var result = await CreateFakeWorkflow().RunAsync(ticket);

        Assert.Same(ticket, result.Analysis.Ticket);
        Assert.Same(ticket, result.Plan.Ticket);
        Assert.Same(ticket, result.Implementation.Ticket);
    }

    // --- Ticket Id ---
    // Generating a missing Id is done by the API endpoint (WorkflowEndpoints),
    // not by the Workflow project: here we check that the provided Id is kept as is.

    [Theory]
    [InlineData("TICKET-42")]
    [InlineData("TICKET-abc12")]
    [InlineData("gh-issue-1234")]
    public async Task RunAsync_PreservesProvidedTicketId(string id)
    {
        var result = await CreateFakeWorkflow().RunAsync(SampleTickets.Create(id));

        Assert.Equal(id, result.Analysis.Ticket.Id);
        Assert.Equal(id, result.Plan.Ticket.Id);
        Assert.Equal(id, result.Implementation.Ticket.Id);
    }

    // --- Error handling / stop on failure ---

    [Fact]
    public async Task RunAsync_WhenPlannerFails_PropagatesExceptionAndStops()
    {
        var failure = new InvalidOperationException("planner failed");
        var (workflow, _, _, developer, reviewer) = CreateSpyWorkflow(plannerFails: failure);

        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(
            () => workflow.RunAsync(SampleTickets.Create()));

        Assert.Same(failure, thrown);
        Assert.Equal(new[] { "analyst", "planner" }, _log.Calls);
        Assert.Null(developer.ReceivedPlan);
        Assert.Null(reviewer.ReceivedImplementation);
    }

    [Fact]
    public async Task RunAsync_WhenDeveloperFails_PropagatesExceptionAndNeverCallsReviewer()
    {
        var failure = new InvalidOperationException("developer failed");
        var (workflow, _, _, _, reviewer) = CreateSpyWorkflow(developerFails: failure);

        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(
            () => workflow.RunAsync(SampleTickets.Create()));

        Assert.Same(failure, thrown);
        Assert.Equal(new[] { "analyst", "planner", "developer" }, _log.Calls);
        Assert.Null(reviewer.ReceivedImplementation);
    }

    // --- JSON contract exposed by the API ---

    [Fact]
    public async Task WorkflowResult_SerializedToJson_DoesNotExposeEmbeddedTicket()
    {
        var result = await CreateFakeWorkflow().RunAsync(SampleTickets.Create());

        var json = JsonSerializer.Serialize(result, JsonSerializerOptions.Web);
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        Assert.False(root.GetProperty("analysis").TryGetProperty("ticket", out _));
        Assert.False(root.GetProperty("plan").TryGetProperty("ticket", out _));
        Assert.False(root.GetProperty("implementation").TryGetProperty("ticket", out _));
        Assert.True(root.GetProperty("review").TryGetProperty("verdict", out _));
    }
}
