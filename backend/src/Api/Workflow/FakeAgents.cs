namespace Api.Workflow;

// Fixed responses let the frontend flow be demonstrated before real agents exist.
public sealed class FakeAnalysisAgent : IAnalysisAgent
{
    public Task<AnalysisResult> AnalyzeAsync(Ticket ticket) => Task.FromResult(
        new AnalysisResult(
            $"Le ticket demande : {ticket.Title}",
            []));
}

public sealed class FakePlanningAgent : IPlanningAgent
{
    public Task<PlanResult> CreatePlanAsync(Ticket ticket, AnalysisResult analysis) => Task.FromResult(
        new PlanResult(
        [
            "Comprendre le besoin et les critères d'acceptation.",
            "Repérer les fichiers à modifier.",
            "Réaliser le changement demandé.",
            "Vérifier le résultat par rapport aux critères."
        ]));
}

public sealed class FakeImplementationAgent : IImplementationAgent
{
    public Task<ImplementationResult> ImplementAsync(Ticket ticket, PlanResult plan) => Task.FromResult(
        new ImplementationResult(
            "Étape simulée : aucun fichier du projet n'a été modifié.",
            []));
}

public sealed class FakeReviewAgent : IReviewAgent
{
    public Task<ReviewResult> ReviewAsync(Ticket ticket, ImplementationResult implementation) => Task.FromResult(
        new ReviewResult(
            "À vérifier",
            "La revue est simulée ; les critères ne peuvent pas être validés sans implémentation réelle."));
}
