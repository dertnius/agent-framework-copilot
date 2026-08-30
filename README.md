# GitHub Copilot SDK + Microsoft Agent Framework demos (.NET 10)

Runnable versions of every section of
[Build AI agents with GitHub Copilot SDK and Microsoft Agent Framework](https://devblogs.microsoft.com/agent-framework/build-ai-agents-with-github-copilot-sdk-and-microsoft-agent-framework/).

**No API keys, no Azure subscription, no `AZURE_OPENAI_ENDPOINT`.** Everything authenticates
through the GitHub Copilot CLI.

## Prerequisites

- **.NET 10 SDK**
- **GitHub Copilot CLI** on your `PATH` and signed in.
  Check with `copilot --version`; if you are not signed in, run `copilot` and use `/login`.
- **Node.js** — only for the `mcp` demo, which launches an MCP server via `npx`.

## Run

```
dotnet run --project HelloCopilotAgent
```

...for a menu, or pick one directly:

```
dotnet run --project HelloCopilotAgent -- workflow
```

| # | Name | Article section |
|---|------|-----------------|
| 1 | `basic` | Create a GitHub Copilot Agent |
| 2 | `tools` | Add Function Tools |
| 3 | `streaming` | Stream Responses |
| 4 | `multiturn` | Multi-Turn Conversations |
| 5 | `perms` | Enable Permissions |
| 6 | `mcp` | Connect MCP Servers |
| 7 | `workflow` | Use GitHub Copilot in a Multi-Agent Workflow |

Demos 2, 5, and 6 let Copilot run tools, so they prompt for approval. When stdin is
redirected (`echo "" | dotnet run --project HelloCopilotAgent -- perms`) the shared handler in `HelloCopilotAgent/Demos/Permission.cs`
auto-approves, since there is nobody to ask.

## Running the multi-agent workflow without Azure

The article's final section pairs an **Azure OpenAI** copywriter with a **GitHub Copilot**
reviewer, to show a workflow spanning two providers. That requires an Azure OpenAI
deployment, the Azure CLI, and `az login`.

`AgentWorkflowBuilder` accepts any `AIAgent`, so `HelloCopilotAgent/Demos/MultiAgentWorkflow.cs` builds
**both** roles from GitHub Copilot instead. It is the same `BuildSequential` pipeline and the
same streaming event loop — just one provider, so it runs with nothing but the Copilot CLI.

To restore the article's cross-provider version, swap the writer for a `ChatClientAgent`
over `AzureOpenAIClient` (add the `Azure.AI.OpenAI` and `Azure.Identity` packages) and set
`AZURE_OPENAI_ENDPOINT` / `AZURE_OPENAI_DEPLOYMENT_NAME`. The rest of the file is unchanged.

## Corrections to the article's code

The post was written against an early preview. Its snippets do **not** compile or work
against the released packages. Every difference below was verified by building and running:

| Article | Actual |
| --- | --- |
| `using GitHub.Copilot.SDK;` | `using GitHub.Copilot;` (+ `GitHub.Copilot.Rpc` for `PermissionDecision`) |
| `dotnet add package ... --prerelease` | stable: `Microsoft.Agents.AI.GitHub.Copilot` 1.19.0 |
| `PermissionRequestResult { Kind = "approved" }` | `PermissionDecision.ApproveOnce()` / `.Reject()` |
| `agent.GetNewSessionAsync()` | `agent.CreateSessionAsync()` |
| `McpLocalServerConfig` / `McpRemoteServerConfig` | `McpStdioServerConfig` / `McpHttpServerConfig` |
| `McpServers = new Dictionary<string, object>` | `Dictionary<string, McpServerConfig>` |
| `Type = "stdio"` on an MCP config | `Type` is a read-only override — don't set it |
| `InProcessExecution.StreamAsync(...)` | `InProcessExecution.RunStreamingAsync(...)` |

Two more that compile but misbehave:

- **`AsAIAgent(ownsClient: true)` is ambiguous** (CS0121) across the two optional-argument
  overloads. Naming `sessionConfig: null` pins it to the `SessionConfig` overload.
- **Function tools silently never fire.** The article's tools snippet passes `tools:` and
  `instructions:` but no permission handler. Copilot gates custom tool calls behind a
  permission request, so the call is denied and the model answers *"I'm unable to access live
  weather data"* — with no error. `Tools` must be registered together with
  `OnPermissionRequest`, as the official integration tests do. See `HelloCopilotAgent/Demos/FunctionTools.cs`.

`GHCP001` is suppressed in the `.csproj` because the Copilot SDK surface is still marked
experimental — the official Agent Framework sample does the same.

## Note on first build

The Copilot SDK's build targets download a bundled Copilot CLI (~168 MB) into `obj/` on the
first build, so expect several minutes. Later builds take about a second.
