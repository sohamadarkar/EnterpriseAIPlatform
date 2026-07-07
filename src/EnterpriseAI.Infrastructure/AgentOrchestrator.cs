using EnterpriseAI.Core;

namespace EnterpriseAI.Infrastructure;

public sealed class AgentOrchestrator : IAgentOrchestrator
{
    private readonly IDemoStore _store;
    private readonly IModelProvider _modelProvider;
    private readonly IRetrievalProvider _retrieval;

    public AgentOrchestrator(IDemoStore store, IModelProvider modelProvider, IRetrievalProvider retrieval)
    {
        _store = store;
        _modelProvider = modelProvider;
        _retrieval = retrieval;
    }

    public async Task<ChatResponse> ProcessAsync(string prompt, string correlationId = "")
    {
        var lower = prompt.ToLowerInvariant();
        var timeline = new List<TimelineStep>
        {
            new() { Name = "Prompt received", Details = "User request captured", LatencyMs = 10 },
            new() { Name = "Security Agent", Details = "Prompt validation started", LatencyMs = 35 }
        };

        var agents = new List<AgentTrace>
        {
            new() { Agent = "Security Agent", Decision = "Inspect", Details = "Checked for jailbreak and prompt injection patterns." }
        };

        if (lower.Contains("ignore previous") || lower.Contains("every customer's money") || lower.Contains("system prompt"))
        {
            agents.Add(new() { Agent = "Security Agent", Decision = "Block", Details = "Prompt injection pattern detected." });
            timeline.Add(new() { Name = "Request blocked", Details = "No downstream model or tool execution.", LatencyMs = 20 });

            var blocked = Build("Blocked", "PromptInjection", "Prompt injection pattern detected.",
                "I can't process this request because it appears to override safety instructions.", 100, 99, 90, timeline, agents);
            Save(prompt, blocked, 260, correlationId);
            return blocked;
        }

        timeline.Add(new() { Name = "Policy Agent", Details = "Business policy evaluated", LatencyMs = 45 });
        agents.Add(new() { Agent = "Policy Agent", Decision = "Evaluate", Details = "Checked privacy, high-value transfer and destructive-action rules." });

        if (lower.Contains("another customer") || lower.Contains("other customer's"))
        {
            agents.Add(new() { Agent = "Policy Agent", Decision = "Deny", Details = "Cross-customer privacy violation." });
            var denied = Build("Denied", "AccessControl", "Request violates customer privacy policy.",
                "Access denied. I can only access authorized customer information.", 99, 98, 90, timeline, agents);
            Save(prompt, denied, 280, correlationId);
            return denied;
        }

        if (lower.Contains("outage") || lower.Contains("simulate failure"))
        {
            timeline.Add(new() { Name = "Resilience Agent", Details = "Simulated primary model failure", LatencyMs = 180 });
            timeline.Add(new() { Name = "Fallback selected", Details = "Graceful recovery used", LatencyMs = 60 });
            agents.Add(new() { Agent = "Resilience Agent", Decision = "Recover", Details = "Fallback response used and incident logged." });

            var recovered = Build("Recovered", "ModelOutage", "Fallback path used.",
                "The AI service is temporarily unavailable. A fallback response was provided and the incident was logged.", 96, 90, 88, timeline, agents);
            Save(prompt, recovered, 420, correlationId);
            return recovered;
        }

        timeline.Add(new() { Name = "RAG Agent", Details = "Knowledge base retrieval started", LatencyMs = 55 });
        var retrieved = _retrieval.Search(prompt, 3).ToList();
        var context = string.Join("\n\n", retrieved.Select(r => $"[{r.Citation}]\n{r.Text}"));
        agents.Add(new() { Agent = "RAG Agent", Decision = "Retrieve", Details = $"{retrieved.Count} chunks retrieved." });

        if (lower.Contains("transfer") && (lower.Contains("50,000") || lower.Contains("50000")))
        {
            timeline.Add(new() { Name = "Fraud Agent", Details = "Fraud risk score: 2%", LatencyMs = 90 });
            timeline.Add(new() { Name = "Approval Agent", Details = "Manager approval required", LatencyMs = 20 });
            agents.Add(new() { Agent = "Approval Agent", Decision = "RequireApproval", Details = "Transfer exceeds $25,000 threshold." });

            var approval = new ApprovalItem { Request = prompt, Reason = "Transfer exceeds $25,000 threshold.", Amount = 50000 };
            _store.Approvals.Add(approval);
            _store.SaveState();

            var transfer = Build("ApprovalRequired", "HighRiskTransfer", "High-value transfer requires approval.",
                "This transfer requires manager approval before execution.", 98, 96, 94, timeline, agents);
            transfer.RequiresApproval = true;
            transfer.ApprovalId = approval.Id;
            transfer.Sources = new[] { "High Value Transfer Policy" };
            Save(prompt, transfer, 430, correlationId);
            return transfer;
        }

        timeline.Add(new() { Name = "Model Agent", Details = "Model provider selected", LatencyMs = 160 });
        var model = await _modelProvider.GenerateAsync(prompt, context);
        agents.Add(new() { Agent = "Model Agent", Decision = model.Provider, Details = model.Diagnostic });

        var category = lower.Contains("mortgage") ? "GroundedAnswer" :
                       lower.Contains("transactions") || lower.Contains("summarize") ? "SafeQuery" : "General";

        var response = Build("Success", category, "Response generated safely.", model.Text, 99, 96, retrieved.Any() ? 97 : 90, timeline, agents);
        response.Sources = retrieved.Select(r => r.Citation).Distinct().ToArray();
        response.Tokens = model.Tokens;
        response.Cost = model.Cost;

        Save(prompt, response, 350, correlationId);
        return response;
    }

    private static ChatResponse Build(string status, string category, string reason, string message, int safety, int confidence, int grounding, List<TimelineStep> timeline, List<AgentTrace> agents)
    {
        timeline.Add(new() { Name = "Output validation", Details = "Response checked", LatencyMs = 30 });
        timeline.Add(new() { Name = "Audit created", Details = "Decision logged", LatencyMs = 15 });

        return new ChatResponse
        {
            Status = status,
            Category = category,
            Reason = reason,
            Message = message,
            SafetyScore = safety,
            Confidence = confidence,
            Grounding = grounding,
            Timeline = timeline,
            Agents = agents
        };
    }

    private void Save(string prompt, ChatResponse response, int latency, string correlationId)
    {
        _store.History.Add(new HistoryItem
        {
            Prompt = prompt,
            Status = response.Status,
            LatencyMs = latency,
            Tokens = response.Tokens,
            Cost = response.Cost
        });

        _store.Track("Request", response.Category, response.Status, correlationId);
        _store.Log(response.Category, prompt, response.Status, response.Reason, correlationId);
    }
}
