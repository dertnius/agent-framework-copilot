using GitHub.Copilot;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace HelloCopilotAgent.Demos;

/// <summary>Article section: "Add Function Tools".</summary>
internal static class FunctionTools
{
    public static async Task RunAsync()
    {
        AIFunction weatherTool = AIFunctionFactory.Create(
            (string location) => $"The weather in {location} is sunny with a high of 25C.",
            "GetWeather",
            "Get the weather for a given location.");

        await using CopilotClient copilotClient = new();
        await copilotClient.StartAsync();

        // NOTE: the article's snippet passes only `tools:` and `instructions:`. That compiles but the
        // tool never fires -- Copilot gates custom tool calls behind a permission request, and with no
        // OnPermissionRequest handler the call is denied and the model answers "I can't do that".
        // Tools and a permission handler must be registered together, as the official tests do.
        SessionConfig sessionConfig = new()
        {
            Tools = [weatherTool],
            SystemMessage = new SystemMessageConfig
            {
                Mode = SystemMessageMode.Append,
                Content = "You are a helpful weather agent. Use the GetWeather tool to answer weather questions.",
            },
            OnPermissionRequest = Permission.Prompt,
        };

        AIAgent agent = copilotClient.AsAIAgent(sessionConfig, ownsClient: true);

        Console.WriteLine(await agent.RunAsync("What's the weather like in Seattle?"));
    }
}
