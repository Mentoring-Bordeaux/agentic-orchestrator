namespace AgenticOrchestrator.Workflow.ConsoleRunner.Temporary;

// Deterministic stand-ins keep the runner usable before real agents are implemented.
public sealed class FakeAnalysisAgent : IAnalysisAgent
{
    public Task<AnalysisResult> AnalyzeAsync(Ticket ticket) => Task.FromResult(
        new AnalysisResult(
            $"Le ticket demande un endpoint GET pour consulter un utilisateur : {ticket.Title}.",
            []));
}

public sealed class FakePlanningAgent : IPlanningAgent
{
    public Task<Plan> CreatePlanAsync(Ticket ticket, AnalysisResult analysis) => Task.FromResult(
        new Plan(
        [
            "Définir le modèle de réponse utilisateur.",
            "Ajouter GET /api/users/{id}.",
            "Gérer les cas utilisateur trouvé et introuvable.",
            "Vérifier le résultat par rapport aux critères d'acceptation."
        ]));
}

public sealed class FakeImplementationAgent : IImplementationAgent
{
    public Task<ImplementationResult> ImplementAsync(Ticket ticket, Plan plan) => Task.FromResult(
        new ImplementationResult(
            "Implémentation simulée : le plan a été parcouru sans modifier de fichier.",
            []));
}

public sealed class FakeReviewAgent : IReviewAgent
{
    public Task<ReviewResult> ReviewAsync(Ticket ticket, ImplementationResult implementation) => Task.FromResult(
        new ReviewResult(
            "À vérifier",
            "La revue est simulée : aucune modification réelle n'a été produite, donc les critères ne peuvent pas être validés."));
}
