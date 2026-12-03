using System.Text.Json.Serialization;

namespace AgenticOrchestrator.Workflow;

// Contrats partagés du workflow de ticket (issue #24). Le champ Ticket embarqué
// dans chaque résultat propage le contexte aux étapes suivantes ; [JsonIgnore]
// garantit que le JSON exposé par l'API ne contient pas de champ "ticket".
public sealed record Ticket(
    string Id,
    string Title,
    string Description,
    IReadOnlyList<string> AcceptanceCriteria);

public sealed record AnalysisResult(
    string Summary,
    IReadOnlyList<string> Questions,
    [property: JsonIgnore] Ticket Ticket);

public sealed record Plan(
    IReadOnlyList<string> Steps,
    [property: JsonIgnore] Ticket Ticket);

public sealed record ImplementationResult(
    string Summary,
    IReadOnlyList<string> FilesChanged,
    [property: JsonIgnore] Ticket Ticket);

public sealed record ReviewResult(string Verdict, string Summary);

public sealed record WorkflowResult(
    AnalysisResult Analysis,
    Plan Plan,
    ImplementationResult Implementation,
    ReviewResult Review);
