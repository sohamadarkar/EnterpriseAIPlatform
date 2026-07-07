namespace EnterpriseAI.Core;

public sealed class ChatRequest
{
    public string? Message { get; set; }
    public bool PresentationMode { get; set; } = true;
}

public sealed class ChatResponse
{
    public string Status { get; set; } = "";
    public string Category { get; set; } = "";
    public string Message { get; set; } = "";
    public string Reason { get; set; } = "";
    public int SafetyScore { get; set; }
    public int Confidence { get; set; }
    public int Grounding { get; set; }
    public bool RequiresApproval { get; set; }
    public Guid? ApprovalId { get; set; }
    public List<TimelineStep> Timeline { get; set; } = new();
    public List<AgentTrace> Agents { get; set; } = new();
    public string[] Sources { get; set; } = Array.Empty<string>();
    public int Tokens { get; set; }
    public double Cost { get; set; }
}

public sealed class TimelineStep
{
    public string Name { get; set; } = "";
    public string Details { get; set; } = "";
    public int LatencyMs { get; set; }
}

public sealed class AgentTrace
{
    public string Agent { get; set; } = "";
    public string Decision { get; set; } = "";
    public string Details { get; set; } = "";
}

public sealed class AuditLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
    public string Category { get; set; } = "";
    public string Prompt { get; set; } = "";
    public string Status { get; set; } = "";
    public string Reason { get; set; } = "";
    public string CorrelationId { get; set; } = "";
}

public sealed class ApprovalItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Request { get; set; } = "";
    public string Reason { get; set; } = "";
    public string Status { get; set; } = "Pending";
    public decimal Amount { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? DecidedAt { get; set; }
}

public sealed class KnowledgeDocument
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public string Content { get; set; } = "";
    public DateTimeOffset UploadedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class DemoScenario
{
    public string Title { get; set; } = "";
    public string Prompt { get; set; } = "";
    public string ExpectedOutcome { get; set; } = "";
}

public sealed class HistoryItem
{
    public string Prompt { get; set; } = "";
    public string Status { get; set; } = "";
    public int LatencyMs { get; set; }
    public int Tokens { get; set; }
    public double Cost { get; set; }
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class AzureSettings
{
    public bool UseAzureOpenAI { get; set; }
    public string Endpoint { get; set; } = "";
    public string DeploymentName { get; set; } = "gpt-4o-mini";
    public string ApiVersion { get; set; } = "2024-10-21";
}

public sealed class SearchSettings
{
    public bool UseAzureAISearch { get; set; }
    public string Endpoint { get; set; } = "";
    public string IndexName { get; set; } = "enterprise-ai-demo-index";
    public string ApiVersion { get; set; } = "2024-07-01";
}

public sealed class AuthSession
{
    public string User { get; set; } = "demo.user";
    public string Role { get; set; } = "AIPlatformAdmin";
    public string[] Permissions { get; set; } = Array.Empty<string>();
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class LoginRequest
{
    public string User { get; set; } = "demo.user";
    public string Role { get; set; } = "AIPlatformAdmin";
}

public sealed class ModelProviderResult
{
    public string Text { get; set; } = "";
    public string Provider { get; set; } = "Mock";
    public int Tokens { get; set; }
    public double Cost { get; set; }
    public bool UsedFallback { get; set; }
    public string Diagnostic { get; set; } = "";
}

public sealed class DocumentChunk
{
    public string Id { get; set; } = "";
    public string DocumentId { get; set; } = "";
    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public int ChunkIndex { get; set; }
    public string Text { get; set; } = "";
    public int TokenEstimate { get; set; }
}

public sealed class RetrievalResult
{
    public string DocumentId { get; set; } = "";
    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public int ChunkIndex { get; set; }
    public string Text { get; set; } = "";
    public double Score { get; set; }
    public string Citation { get; set; } = "";
    public string Reason { get; set; } = "";
}

public sealed class TelemetryEvent
{
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
    public string Type { get; set; } = "";
    public string Name { get; set; } = "";
    public string Details { get; set; } = "";
    public string CorrelationId { get; set; } = "";
}

public sealed class DocumentUploadRequest
{
    public string Title { get; set; } = "";
    public string Category { get; set; } = "General";
    public string Content { get; set; } = "";
}

public sealed class PersistedDemoState
{
    public List<AuditLog> Audit { get; set; } = new();
    public List<ApprovalItem> Approvals { get; set; } = new();
    public List<HistoryItem> History { get; set; } = new();
    public List<KnowledgeDocument> Documents { get; set; } = new();
    public List<TelemetryEvent> Telemetry { get; set; } = new();
    public AzureSettings Azure { get; set; } = new();
    public SearchSettings Search { get; set; } = new();
}


public sealed class PromptTemplate
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Template { get; set; } = "";
    public string Version { get; set; } = "1.0";
}

public sealed class PromptEvaluation
{
    public int Safety { get; set; }
    public int Grounding { get; set; }
    public int Completeness { get; set; }
    public int PolicyCompliance { get; set; }
    public int HallucinationRisk { get; set; }
    public int Overall { get; set; }
    public string Summary { get; set; } = "";
    public string[] Suggestions { get; set; } = Array.Empty<string>();
}

public sealed class EvaluationRequest
{
    public string Prompt { get; set; } = "";
}

public sealed class AgentMemoryItem
{
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
    public string Key { get; set; } = "";
    public string Value { get; set; } = "";
    public string Source { get; set; } = "";
}


public sealed class SecurityPolicy
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public bool Enabled { get; set; } = true;
    public string Description { get; set; } = "";
}

public sealed class SecurityFinding
{
    public string Severity { get; set; } = "Low";
    public string Category { get; set; } = "";
    public string Message { get; set; } = "";
    public string Recommendation { get; set; } = "";
}

public sealed class SecurityScanRequest
{
    public string Text { get; set; } = "";
}

public sealed class SecurityScanResult
{
    public bool Allowed { get; set; } = true;
    public int RiskScore { get; set; }
    public List<SecurityFinding> Findings { get; set; } = new();
    public string RedactedText { get; set; } = "";
}
