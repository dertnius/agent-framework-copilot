using GitHub.Copilot;
using Microsoft.Agents.AI;

namespace HelloCopilotAgent.Demos;

/// <summary>Article section: "Connect MCP Servers".</summary>
internal static class McpServers
{
    public static async Task RunAsync()
    {
        await using CopilotClient copilotClient = new();
        await copilotClient.StartAsync();

        SessionConfig sessionConfig = new()
        {
            OnPermissionRequest = Permission.Prompt,
            McpServers = new Dictionary<string, McpServerConfig>
            {
                // Local stdio server (requires Node.js; npx downloads it on first use).
                ["filesystem"] = new McpStdioServerConfig
                {
                    Command = "npx",
                    Args = ["-y", "@modelcontextprotocol/server-filesystem", "."],
                    Tools = ["*"],
                },
                // Remote HTTP server.
                ["microsoft-learn"] = new McpHttpServerConfig
                {
                    Url = "https://learn.microsoft.com/api/mcp",
                    Tools = ["*"],
                },
            },
        };

        AIAgent agent = copilotClient.AsAIAgent(sessionConfig, ownsClient: true);

        Console.WriteLine(await agent.RunAsync(
            "Search Microsoft Learn for 'Azure Functions' and summarize the top result"));
    }
}
