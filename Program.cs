using System;
using System.Linq;
using Microsoft.Extensions.AI;
using OllamaSharp;

var publicUrl = Environment.GetEnvironmentVariable("OLLAMA_BASE_URL")
    ?? "https://refers-pioneer-else-knowing.trycloudflare.com";
var requestedModel = Environment.GetEnvironmentVariable("OLLAMA_MODEL")
    ?? "llama3.2";
var projectContext = Environment.GetEnvironmentVariable("PROJECT_CONTEXT")
    ?? "A .NET application. Ask for project details when they are needed.";

var uri = new Uri(publicUrl);
var ollama = new OllamaApiClient(uri);

Console.WriteLine($"Connecting to {publicUrl}...");

try
{
    var models = (await ollama.ListLocalModelsAsync()).ToList();
    if (models.Count == 0)
    {
        Console.WriteLine("Connected, but no models were found on the Ollama server.");
        return;
    }

    Console.WriteLine("Available models:");
    foreach (var model in models)
    {
        Console.WriteLine($" - {model.Name}");
    }

    var selectedModel = models.FirstOrDefault(model =>
        model.Name.StartsWith(requestedModel, StringComparison.OrdinalIgnoreCase));
    ollama.SelectedModel = selectedModel?.Name ?? models[0].Name;

    Console.WriteLine($"\nUsing model: {ollama.SelectedModel}");

    var contextService = new ProjectContextService(projectContext);
    IList<AITool> tools =
    [
        AIFunctionFactory.Create(
            contextService.GetProjectContext,
            "get_project_context",
            "Returns the current project's description and constraints.")
    ];

    var agent = ArchitectureAssistantFactory.Create(ollama, tools);
    var session = await agent.CreateSessionAsync();

    Console.WriteLine("Ask about .NET architecture, application design, or services (type 'exit' to quit).\n");

    while (true)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("You: ");
        Console.ResetColor();

        var input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input) ||
            input.Equals("exit", StringComparison.OrdinalIgnoreCase))
        {
            break;
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("Assistant: ");
        Console.ResetColor();

        var response = await agent.RunAsync(input, session);
        Console.WriteLine(response.Text);
    }
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"\nError: {ex.GetBaseException().Message}");
    Console.ResetColor();
}
