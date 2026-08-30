using GitHub.Copilot;
using GitHub.Copilot.Rpc;

namespace HelloCopilotAgent.Demos;

/// <summary>
/// Shared permission handler used by the demos that let Copilot run tools.
/// </summary>
internal static class Permission
{
    /// <summary>
    /// Prompts on the console for approval. When stdin is redirected (CI, piped input)
    /// there is nobody to ask, so the request is approved automatically.
    /// </summary>
    public static Task<PermissionDecision> Prompt(PermissionRequest request, PermissionInvocation invocation)
    {
        Console.WriteLine($"\n[Permission Request: {request.Kind}]");

        if (Console.IsInputRedirected)
        {
            Console.WriteLine("Approve? (y/n): y  (auto-approved: no interactive console)");
            return Task.FromResult(PermissionDecision.ApproveOnce());
        }

        Console.Write("Approve? (y/n): ");
        string? input = Console.ReadLine()?.Trim().ToUpperInvariant();

        return Task.FromResult(input is "Y" or "YES"
            ? PermissionDecision.ApproveOnce()
            : PermissionDecision.Reject("Denied by user."));
    }
}
