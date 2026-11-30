using System.Text.Json;
using AgenticOrchestrator.Workflow.ConsoleRunner.Temporary;

if (args.Length > 1)
{
    Console.Error.WriteLine("Usage : dotnet run -- [chemin/vers/ticket.json]");
    return 1;
}

var ticketPath = args.Length == 1
    ? Path.GetFullPath(args[0])
    : Path.Combine(AppContext.BaseDirectory, "Samples", "sample-ticket.json");

if (!File.Exists(ticketPath))
{
    Console.Error.WriteLine($"Fichier ticket introuvable : {ticketPath}");
    return 1;
}

try
{
    var json = await File.ReadAllTextAsync(ticketPath);
    var ticket = JsonSerializer.Deserialize<Ticket>(json, new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    });

    if (ticket is null || string.IsNullOrWhiteSpace(ticket.Title))
    {
        Console.Error.WriteLine("Ticket invalide : le champ 'title' est obligatoire et ne doit pas être vide.");
        return 1;
    }

    if (string.IsNullOrWhiteSpace(ticket.Id)
        || string.IsNullOrWhiteSpace(ticket.Description)
        || ticket.AcceptanceCriteria is null
        || ticket.AcceptanceCriteria.Count == 0)
    {
        Console.Error.WriteLine("Ticket invalide : 'id', 'description' et au moins un 'acceptanceCriteria' sont requis.");
        return 1;
    }

    Console.WriteLine($"Ticket : {ticket.Id} — {ticket.Title}");
    Console.WriteLine($"Description : {ticket.Description}");
    Console.WriteLine("Critères d'acceptation :");
    foreach (var criterion in ticket.AcceptanceCriteria)
    {
        Console.WriteLine($"  - {criterion}");
    }

    var workflow = new SequentialWorkflow(
        new FakeAnalysisAgent(),
        new FakePlanningAgent(),
        new FakeImplementationAgent(),
        new FakeReviewAgent());

    var result = await workflow.RunAsync(ticket);

    Console.WriteLine("\nRésultats du workflow :");
    Console.WriteLine($"[1] Analyse : {result.Analysis.Summary}");
    Console.WriteLine($"[2] Plan ({result.Plan.Steps.Count} étapes) :");
    foreach (var step in result.Plan.Steps)
    {
        Console.WriteLine($"  - {step}");
    }
    Console.WriteLine($"[3] Implémentation : {result.Implementation.Summary}");
    Console.WriteLine($"[4] Revue — {result.Review.Verdict} : {result.Review.Summary}");

    return 0;
}
catch (JsonException exception)
{
    Console.Error.WriteLine($"Le JSON du ticket est invalide : {exception.Message}");
    return 1;
}
catch (IOException exception)
{
    Console.Error.WriteLine($"Impossible de lire le fichier ticket : {exception.Message}");
    return 1;
}
catch (Exception exception)
{
    Console.Error.WriteLine($"Le workflow a échoué : {exception.Message}");
    return 1;
}
