namespace Api.Workflow;

// Contrat HTTP de la requête de lancement. L'Id est optionnel : quand le client
// (ex. le formulaire /tickets) n'en fournit pas, l'API en génère un.
public sealed record WorkflowTicketRequest(
    string? Id,
    string? Title,
    string? Description,
    IReadOnlyList<string>? AcceptanceCriteria);
