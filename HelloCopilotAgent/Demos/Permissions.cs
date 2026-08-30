using GitHub.Copilot;
using Microsoft.Agents.AI;

namespace HelloCopilotAgent.Demos;

/// <summary>Article section: "Enable Permissions".</summary>
internal static class Permissions
{
    public static async Task RunAsync()
    {
        await using CopilotClient copilotClient = new();
        await copilotClient.StartAsync();

        // Copilot asks before it runs a shell command, reads a file, or fetches a URL.
        SessionConfig sessionConfig = new()
        {
            OnPermissionRequest = Permission.Prompt,
        };

        AIAgent agent = copilotClient.AsAIAgent(sessionConfig, ownsClient: true);

        Console.WriteLine(await agent.RunAsync("List all files in the current directory"));
    }
}
