using GitHub.Copilot;
using Microsoft.Agents.AI;

namespace HelloCopilotAgent.Demos;

/// <summary>Article section: "Create a GitHub Copilot Agent".</summary>
internal static class BasicAgent
{
    public static async Task RunAsync()
    {
        await using CopilotClient copilotClient = new();
        await copilotClient.StartAsync();

        AIAgent agent = copilotClient.AsAIAgent(sessionConfig: null, ownsClient: true);

        Console.WriteLine(await agent.RunAsync("What is Microsoft Agent Framework? Answer in two sentences."));
    }
}
