using GitHub.Copilot;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.GitHub.Copilot;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace HelloCopilotAgent.Demos;

/// <summary>
/// Article section: "Use GitHub Copilot in a Multi-Agent Workflow".
///
/// The article pairs an Azure OpenAI copywriter with a GitHub Copilot reviewer to show that
/// a workflow can mix providers. AgentWorkflowBuilder accepts any AIAgent, so this version
/// builds both roles from GitHub Copilot instead — same sequential pipeline, no Azure
/// subscription, no AZURE_OPENAI_ENDPOINT, no az login.
/// </summary>
internal static class MultiAgentWorkflow
{
    private const double NanoAiuPerAiu = 1_000_000_000;
    private const decimal UsdPerAiu = 0.01m;

    private static void LogUsage(string agentName, SessionEvent sessionEvent)
    {
        if (sessionEvent is not AssistantUsageEvent usage)
        {
            return;
        }

        double nanoAiu = usage.Data.CopilotUsage?.TotalNanoAiu ?? 0;
    decimal costUsd = (decimal)(nanoAiu / NanoAiuPerAiu) * UsdPerAiu;
        Console.WriteLine($"\n[{agentName} output] model: {usage.Data.Model ?? "unknown"}");
    Console.WriteLine($"[{agentName} output] credits: {nanoAiu} nano-AIU (${costUsd:F6} USD)");
    }

    public static async Task RunAsync()
    {
        await using CopilotClient copilotClient = new();
        await copilotClient.StartAsync();

        SessionConfig writerSessionConfig = new()
        {
            OnEvent = evt => LogUsage("writer", evt),
            SystemMessage = new SystemMessageConfig
            {
                Content = "You are a concise copywriter. Provide a single, punchy marketing sentence based on the prompt. Output only the sentence."
            }
        };

        SessionConfig reviewerSessionConfig = new()
        {
            OnEvent = evt => LogUsage("reviewer", evt),
            SystemMessage = new SystemMessageConfig
            {
                Content = "You are a thoughtful reviewer. The previous assistant message is a proposed marketing tagline. Do NOT repeat or rewrite it. Reply with 2-3 short bullets of specific critique, then a one-line verdict."
            }
        };

        // Both agents share one client; ownsClient stays false so the `await using` above disposes it.
        await using GitHubCopilotAgent writer = new(
            copilotClient: copilotClient,
            sessionConfig: writerSessionConfig,
            ownsClient: false,
            id: "writer",
            name: "writer",
            description: "Writes marketing copy.");

        await using GitHubCopilotAgent reviewer = new(
            copilotClient: copilotClient,
            sessionConfig: reviewerSessionConfig,
            ownsClient: false,
            id: "reviewer",
            name: "reviewer",
            description: "Reviews marketing copy.");

        // Sequential pipeline: writer -> reviewer.
        Workflow workflow = AgentWorkflowBuilder.BuildSequential(writer, reviewer);

        const string Prompt = "Write a tagline for a new .NET SDK that builds AI agents.";
        Console.WriteLine($"User: {Prompt}");

        await using StreamingRun run = await InProcessExecution.RunStreamingAsync(
            workflow, new List<ChatMessage> { new(ChatRole.User, Prompt) });
        await run.TrySendMessageAsync(new TurnToken(emitEvents: true));

        string? lastExecutorId = null;
        await foreach (WorkflowEvent evt in run.WatchStreamAsync())
        {
            switch (evt)
            {
                case AgentResponseUpdateEvent e:
                    if (e.ExecutorId != lastExecutorId)
                    {
                        lastExecutorId = e.ExecutorId;
                        Console.WriteLine($"\n--- {e.ExecutorId.Split('_')[0]} ---");
                    }

                    Console.Write(e.Update.Text);
                    break;

                case WorkflowOutputEvent:
                    Console.WriteLine();
                    return;

                case WorkflowErrorEvent error:
                    Console.Error.WriteLine(error.Exception?.ToString() ?? "Unknown workflow error.");
                    return;
            }
        }
    }
}
