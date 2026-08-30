using HelloCopilotAgent.Demos;

// Demos from "Build AI agents with GitHub Copilot SDK and Microsoft Agent Framework"
// https://devblogs.microsoft.com/agent-framework/build-ai-agents-with-github-copilot-sdk-and-microsoft-agent-framework/
//
// Every demo runs on the GitHub Copilot CLI alone -- no API keys, no Azure subscription.
(string Name, string Section, Func<Task> Run)[] demos =
[
    ("basic",     "Create a GitHub Copilot Agent",           BasicAgent.RunAsync),
    ("tools",     "Add Function Tools",                      FunctionTools.RunAsync),
    ("streaming", "Stream Responses",                        Streaming.RunAsync),
    ("multiturn", "Multi-Turn Conversations",                MultiTurn.RunAsync),
    ("perms",     "Enable Permissions",                      Permissions.RunAsync),
    ("mcp",       "Connect MCP Servers",                     McpServers.RunAsync),
    ("workflow",  "Multi-Agent Workflow (Copilot-only)",     MultiAgentWorkflow.RunAsync),
];

string? choice = args.FirstOrDefault();

if (choice is null)
{
    Console.WriteLine("GitHub Copilot SDK + Microsoft Agent Framework demos\n");
    for (int i = 0; i < demos.Length; i++)
    {
        Console.WriteLine($"  {i + 1}. {demos[i].Name,-10} {demos[i].Section}");
    }

    Console.Write("\nSelect a demo (number or name): ");
    choice = Console.ReadLine()?.Trim();
}

var demo = int.TryParse(choice, out int index) && index >= 1 && index <= demos.Length
    ? demos[index - 1]
    : demos.FirstOrDefault(d => string.Equals(d.Name, choice, StringComparison.OrdinalIgnoreCase));

if (demo.Run is null)
{
    Console.Error.WriteLine($"Unknown demo '{choice}'. Expected a number 1-{demos.Length} or one of: {string.Join(", ", demos.Select(d => d.Name))}");
    return 1;
}

Console.WriteLine($"\n=== {demo.Section} ===\n");
await demo.Run();
return 0;
