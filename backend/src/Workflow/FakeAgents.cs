namespace AgenticOrchestrator.Workflow;

// Réponses fixes pour démontrer le flux avant l'arrivée des vrais agents (pas de LLM).
public sealed class FakeAnalystAgent : IAnalystAgent
{
    public Task<AnalysisResult> AnalyzeAsync(Ticket ticket) => Task.FromResult(
        new AnalysisResult(
            $"Le ticket demande : {ticket.Title}",
            [],
            ticket));
}

public sealed class FakePlannerAgent : IPlannerAgent
{
    public Task<Plan> CreatePlanAsync(AnalysisResult analysis) => Task.FromResult(
        new Plan(
        [
            "Comprendre le besoin et les critères d'acceptation.",
            "Repérer les fichiers à modifier.",
            "Réaliser le changement demandé.",
            "Vérifier le résultat par rapport aux critères."
        ],
        analysis.Ticket));
}

public sealed class FakeDeveloperAgent : IDeveloperAgent
{
    public Task<ImplementationResult> ImplementAsync(Plan plan) => Task.FromResult(
        new ImplementationResult(
            $"Étape simulée pour « {plan.Ticket.Title} » : aucun fichier du projet n'a été modifié.",
            [],
            plan.Ticket));
}

public sealed class FakeReviewerAgent : IReviewerAgent
{
    public Task<ReviewResult> ReviewAsync(ImplementationResult implementation) => Task.FromResult(
        new ReviewResult(
            "À vérifier",
            "La revue est simulée ; les critères ne peuvent pas être validés sans implémentation réelle."));
}
