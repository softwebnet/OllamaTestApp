# Ollama .NET Architecture Assistant

This console sample uses an Ollama-hosted model as a conversational .NET
architecture assistant. It can discuss service boundaries, application design,
and architecture, and it can call registered .NET functions (tools) to retrieve
project-specific information.

## Run the sample

The project targets .NET 9. Configure the Ollama endpoint and model before
running:

```powershell
$env:OLLAMA_BASE_URL = "https://acrylic-bubble-womens-zinc.trycloudflare.com/"
$env:OLLAMA_MODEL = "llama3.2"
$env:PROJECT_CONTEXT = "ASP.NET Core service using PostgreSQL; modular monolith; .NET 9."
dotnet run
```

`OLLAMA_BASE_URL` defaults to the Cloudflare URL used in this sample, and
`OLLAMA_MODEL` defaults to `llama3.2`. The app checks which models the server
reports and falls back to its first available model if the requested model is
not present. Set `PROJECT_CONTEXT` to a short description of the current
project's stack, requirements, and constraints.

The Cloudflare quick tunnel URL may change and is not an authenticated
production endpoint. Use a private, authenticated endpoint for anything beyond
local experimentation. Keep the model endpoint and credentials on the server;
do not expose them in browser code.

## Reuse the agent in another .NET app

`ArchitectureAssistantFactory` accepts `Microsoft.Extensions.AI.IChatClient`,
so the agent setup is separate from the hosting UI. Create the chat client for
your provider, create tools from your application's services, then create an
agent and one session per conversation:

```csharp
IChatClient chatClient = ollamaClient;
var tools = new List<AITool>
{
    AIFunctionFactory.Create(
        orderService.GetOrderStatusAsync,
        "get_order_status",
        "Gets an order's status by its identifier.")
};

AIAgent agent = ArchitectureAssistantFactory.Create(chatClient, tools);
AgentSession session = await agent.CreateSessionAsync();
AgentResponse response = await agent.RunAsync("How is order 123 progressing?", session);
Console.WriteLine(response.Text);
```

Replace `orderService` with an application service appropriate to your project.
Expose only narrow operations the model needs; enforce authorization and input
validation in the service itself. Treat model output as untrusted. Require
explicit user confirmation before tools perform consequential writes, and
avoid giving tools unrestricted database, filesystem, or network access.

In a web application, keep the model client and agent configuration in the
server-side dependency-injection layer, create or restore a distinct session
for each conversation, and persist session state using an appropriate store if
conversations must survive restarts or span multiple application instances.
Apply the application's normal authentication, authorization, logging, and
rate-limiting policies to requests before invoking the agent.

## Documentation maintenance

Every implementation change must update the relevant README file(s) in the
same change. This includes code, behavior, configuration, dependencies, build
and test setup, and project workflow changes, regardless of size. See
[.github/copilot-instructions.md](.github/copilot-instructions.md) for the
repository's required Copilot documentation practices.
