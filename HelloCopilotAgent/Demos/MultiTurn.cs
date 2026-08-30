using GitHub.Copilot;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.GitHub.Copilot;

namespace HelloCopilotAgent.Demos;

/// <summary>Article section: "Multi-Turn Conversations".</summary>
internal static class MultiTurn
{
    public static async Task RunAsync()
    {
        await using CopilotClient copilotClient = new();
        await copilotClient.StartAsync();

        await using GitHubCopilotAgent agent = new(
            copilotClient,
            instructions: "You are a helpful assistant. Keep your answers short.");

        // A session carries conversation state across turns.
        AgentSession session = await agent.CreateSessionAsync();

        Console.WriteLine("Turn 1 > My name is Alice.");
        Console.WriteLine(await agent.RunAsync("My name is Alice.", session));

        Console.WriteLine("\nTurn 2 > What is my name?");
        AgentResponse response = await agent.RunAsync("What is my name?", session);
        Console.WriteLine(response); // Should mention "Alice".
    }
}
