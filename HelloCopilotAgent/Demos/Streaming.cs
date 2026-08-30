using GitHub.Copilot;
using Microsoft.Agents.AI;

namespace HelloCopilotAgent.Demos;

/// <summary>Article section: "Stream Responses".</summary>
internal static class Streaming
{
    public static async Task RunAsync()
    {
        await using CopilotClient copilotClient = new();
        await copilotClient.StartAsync();

        AIAgent agent = copilotClient.AsAIAgent(sessionConfig: null, ownsClient: true);

        await foreach (AgentResponseUpdate update in agent.RunStreamingAsync("Tell me a short story."))
        {
            Console.Write(update);
        }

        Console.WriteLine();
    }
}
