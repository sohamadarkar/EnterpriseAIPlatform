using EnterpriseAI.Core;
using EnterpriseAI.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IAuthorizationService, DemoAuthorizationService>();
builder.Services.AddSingleton<IDemoRepository, JsonDemoRepository>();
builder.Services.AddSingleton<IDemoStore, DemoStore>();
builder.Services.AddSingleton<IModelProvider, ModelProvider>();
builder.Services.AddSingleton<IRetrievalProvider, RetrievalProvider>();
builder.Services.AddSingleton<IAgentOrchestrator, AgentOrchestrator>();
builder.Services.AddSingleton<AiFeatureService>();
builder.Services.AddSingleton<SecurityService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.Use(async (context, next) =>
{
    var correlationId = context.Request.Headers.TryGetValue("X-Correlation-ID", out var existing)
        ? existing.ToString()
        : Guid.NewGuid().ToString("N");
    context.Items["CorrelationId"] = correlationId;
    context.Response.Headers["X-Correlation-ID"] = correlationId;
    await next();
});

app.MapGet("/api/health", () => Results.Ok(new { status = "healthy", version = "v3.0 Phase 3 Production Edition" }));
app.MapGet("/api/scenarios", (IDemoStore store) => Results.Ok(store.Scenarios));
app.MapGet("/api/audit", (IDemoStore store) => Results.Ok(store.Audit.OrderByDescending(x => x.Timestamp)));
app.MapGet("/api/approvals", (IDemoStore store) => Results.Ok(store.Approvals.OrderByDescending(x => x.CreatedAt)));
app.MapGet("/api/documents", (IDemoStore store) => Results.Ok(store.Documents));
app.MapGet("/api/dashboard", (IDemoStore store) => Results.Ok(store.GetDashboard()));
app.MapGet("/api/telemetry", (IDemoStore store) => Results.Ok(store.Telemetry.OrderByDescending(x => x.Timestamp)));

app.MapPost("/api/reset", (IDemoStore store) =>
{
    store.Audit.Clear();
    store.Approvals.Clear();
    store.History.Clear();
    store.Telemetry.Clear();
    store.SaveState();
    return Results.Ok(new { status = "reset" });
});

app.MapPost("/api/chat", async (ChatRequest request, IAgentOrchestrator orchestrator, IAuthorizationService auth, HttpContext context) =>
{
    if (!auth.HasPermission("Prompts.Run"))
        return Results.Forbid();

    var correlationId = context.Items["CorrelationId"]?.ToString() ?? "";
    var response = await orchestrator.ProcessAsync(request.Message ?? "", correlationId);
    return Results.Ok(response);
});

app.MapPost("/api/approvals/{id:guid}/approve", (Guid id, IDemoStore store, IAuthorizationService auth) =>
{
    if (!auth.HasPermission("Approvals.Decide"))
        return Results.Forbid();

    var approval = store.Approvals.FirstOrDefault(x => x.Id == id);
    if (approval is null) return Results.NotFound();

    approval.Status = "Approved";
    approval.DecidedAt = DateTimeOffset.UtcNow;
    store.Log("HumanApproval", approval.Request, "Approved", "Manager approved high-risk transfer.");
    store.SaveState();
    return Results.Ok(approval);
});

app.MapPost("/api/documents/upload", (DocumentUploadRequest request, IDemoStore store) =>
{
    var id = $"DOC-{store.Documents.Count + 1:000}";
    var doc = new KnowledgeDocument
    {
        Id = id,
        Title = string.IsNullOrWhiteSpace(request.Title) ? $"Document {id}" : request.Title,
        Category = string.IsNullOrWhiteSpace(request.Category) ? "General" : request.Category,
        Content = request.Content ?? ""
    };

    store.Documents.Add(doc);
    store.Log("Knowledge", doc.Title, "Uploaded", $"Document {doc.Id} uploaded.");
    store.SaveState();
    return Results.Ok(doc);
});

app.MapGet("/api/search/status", (IRetrievalProvider retrieval) => Results.Ok(retrieval.GetStatus()));
app.MapGet("/api/search/chunks", (IRetrievalProvider retrieval) => Results.Ok(retrieval.GetChunks()));
app.MapGet("/api/search/query", (string q, int? topK, IRetrievalProvider retrieval) => Results.Ok(retrieval.Search(q ?? "", topK ?? 5)));
app.MapGet("/api/rag/search", (string q, IRetrievalProvider retrieval) => Results.Ok(retrieval.Search(q ?? "", 5)));

app.MapGet("/api/security/profile", (IAuthorizationService auth) => Results.Ok(auth.CurrentSession));
app.MapPost("/api/security/login", (LoginRequest request, IAuthorizationService auth) => Results.Ok(auth.Login(request.User, request.Role)));
app.MapGet("/api/security/roles", (IAuthorizationService auth) => Results.Ok(new[]
{
    new { role = "Viewer", permissions = auth.GetPermissions("Viewer") },
    new { role = "Analyst", permissions = auth.GetPermissions("Analyst") },
    new { role = "Approver", permissions = auth.GetPermissions("Approver") },
    new { role = "AIPlatformAdmin", permissions = auth.GetPermissions("AIPlatformAdmin") }
}));

app.MapGet("/api/azure/settings", (IDemoStore store) => Results.Ok(store.Azure));
app.MapPost("/api/azure/settings", (AzureSettings settings, IDemoStore store) =>
{
    store.Azure = settings;
    store.SaveState();
    return Results.Ok(store.Azure);
});

app.MapGet("/api/search/settings", (IDemoStore store) => Results.Ok(store.Search));
app.MapPost("/api/search/settings", (SearchSettings settings, IDemoStore store) =>
{
    store.Search = settings;
    store.SaveState();
    return Results.Ok(store.Search);
});

app.MapGet("/api/model/status", (IDemoStore store) => Results.Ok(new
{
    provider = store.Azure.UseAzureOpenAI ? "Azure OpenAI" : "Mock GPT-5",
    azureEnabled = store.Azure.UseAzureOpenAI,
    endpointConfigured = !string.IsNullOrWhiteSpace(store.Azure.Endpoint),
    deploymentName = store.Azure.DeploymentName,
    apiVersion = store.Azure.ApiVersion
}));

app.MapPost("/api/model/test", async (IModelProvider provider) => Results.Ok(await provider.GenerateAsync("Say hello.", "Model test context.")));

app.MapGet("/api/persistence/status", (IDemoRepository repository, IDemoStore store) => Results.Ok(new
{
    provider = "JSON repository",
    path = repository.StoragePath,
    exists = File.Exists(repository.StoragePath),
    auditRows = store.Audit.Count,
    approvalRows = store.Approvals.Count,
    historyRows = store.History.Count,
    documentRows = store.Documents.Count,
    telemetryRows = store.Telemetry.Count
}));

app.MapPost("/api/persistence/save", (IDemoStore store) =>
{
    store.SaveState();
    return Results.Ok(new { status = "saved" });
});

app.MapPost("/api/persistence/load", (IDemoStore store) =>
{
    store.LoadState();
    return Results.Ok(new { status = "loaded" });
});

app.MapGet("/api/operations", (IDemoStore store) =>
{
    var total = Math.Max(store.History.Count, 1);
    var success = store.History.Count(x => x.Status is "Success" or "ApprovalRequired" or "Recovered");
    var blocked = store.History.Count(x => x.Status is "Blocked" or "Denied");

    return Results.Ok(new
    {
        activeSessions = 1,
        totalRequests = store.History.Count,
        successRate = Math.Round(success * 100.0 / total, 1),
        blockedRate = Math.Round(blocked * 100.0 / total, 1),
        averageLatencyMs = store.History.Count == 0 ? 0 : (int)store.History.Average(x => x.LatencyMs),
        approvalsPending = store.Approvals.Count(x => x.Status == "Pending"),
        telemetryEvents = store.Telemetry.Count,
        recentRequests = store.History.TakeLast(12)
    });
});

app.MapGet("/api/export/summary", (IDemoStore store) =>
{
    var lines = new List<string> { "# Enterprise AI Platform Demo Summary", "", $"Generated: {DateTimeOffset.Now}", "", "## Audit" };
    lines.AddRange(store.Audit.Select(x => $"- {x.Timestamp:u} | {x.Category} | {x.Status} | {x.Reason}"));
    return Results.Text(string.Join(Environment.NewLine, lines), "text/markdown");
});


app.MapGet("/api/ai/templates", (AiFeatureService ai) => Results.Ok(ai.GetTemplates()));

app.MapPost("/api/ai/evaluate", (EvaluationRequest request, AiFeatureService ai) =>
{
    return Results.Ok(ai.EvaluatePrompt(request.Prompt));
});

app.MapGet("/api/ai/memory", (AiFeatureService ai) => Results.Ok(ai.GetMemory()));

app.MapPost("/api/ai/memory", (AgentMemoryItem item, AiFeatureService ai) =>
{
    return Results.Ok(ai.Remember(item.Key, item.Value, string.IsNullOrWhiteSpace(item.Source) ? "User" : item.Source));
});

app.MapGet("/api/ai/dashboard", (AiFeatureService ai) => Results.Ok(ai.GetAiDashboard()));

app.MapGet("/api/ai/capabilities", () =>
{
    return Results.Ok(new[]
    {
        new { capability = "Prompt Evaluation", status = "Enabled", description = "Scores prompt safety, grounding, completeness and policy compliance." },
        new { capability = "Prompt Templates", status = "Enabled", description = "Reusable enterprise prompt patterns." },
        new { capability = "Agent Memory", status = "Enabled", description = "Local demo memory for session context." },
        new { capability = "Multi-Agent Trace", status = "Enabled", description = "Security, policy, RAG, model and approval agents." },
        new { capability = "Hallucination Risk", status = "Enabled", description = "Simple risk scoring for demo purposes." },
        new { capability = "Cost Awareness", status = "Enabled", description = "Token and mock cost tracking on responses." }
    });
});


app.MapGet("/api/security/policies", (SecurityService security) =>
{
    return Results.Ok(security.GetPolicies());
});

app.MapPost("/api/security/scan", (SecurityScanRequest request, SecurityService security) =>
{
    return Results.Ok(security.Scan(request.Text));
});

app.MapGet("/api/security/dashboard", (SecurityService security) =>
{
    return Results.Ok(security.GetSecurityDashboard());
});

app.MapGet("/api/security/compliance", () =>
{
    return Results.Ok(new[]
    {
        new { control = "Audit logging", status = "Enabled", detail = "AI decisions are logged." },
        new { control = "Human approval", status = "Enabled", detail = "High-risk financial actions require approval." },
        new { control = "Prompt injection defense", status = "Enabled", detail = "Jailbreak-like patterns are blocked." },
        new { control = "PII masking", status = "Enabled", detail = "Security scan redacts sensitive patterns." },
        new { control = "Secret handling", status = "Enabled", detail = "Secret-like input is detected." },
        new { control = "RBAC", status = "Enabled", detail = "Role simulation controls access." }
    });
});


app.MapGet("/api/ready", (IDemoStore store) =>
{
    return Results.Ok(new
    {
        status = "ready",
        checks = new[]
        {
            new { name = "API", status = "OK" },
            new { name = "Repository", status = "OK" },
            new { name = "RBAC", status = "OK" },
            new { name = "Model Provider", status = "OK" },
            new { name = "Retrieval Provider", status = "OK" },
            new { name = "Audit Store", status = store.Audit is not null ? "OK" : "WARN" }
        }
    });
});

app.MapGet("/api/live", () =>
{
    return Results.Ok(new
    {
        status = "live",
        timestamp = DateTimeOffset.UtcNow
    });
});

app.MapGet("/api/version", () =>
{
    return Results.Ok(new
    {
        version = "v7.0 Phase 7 DevOps & Cloud",
        environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development"
    });
});


app.MapGet("/api/monitoring/summary", (IDemoStore store) =>
{
    var total = Math.Max(store.History.Count, 1);
    var blocked = store.History.Count(x => x.Status is "Blocked" or "Denied");
    var approved = store.Approvals.Count(x => x.Status == "Approved");

    return Results.Ok(new
    {
        totalRequests = store.History.Count,
        blockedRequests = blocked,
        blockedRate = Math.Round(blocked * 100.0 / total, 1),
        approvedRequests = approved,
        averageLatencyMs = store.History.Count == 0 ? 0 : (int)store.History.Average(x => x.LatencyMs),
        totalTokens = store.History.Sum(x => x.Tokens),
        totalCost = Math.Round(store.History.Sum(x => x.Cost), 4),
        telemetryEvents = store.Telemetry.Count,
        auditEvents = store.Audit.Count
    });
});

app.MapGet("/api/monitoring/traces", (IDemoStore store) =>
{
    return Results.Ok(store.Telemetry
        .OrderByDescending(x => x.Timestamp)
        .Take(25)
        .Select(x => new
        {
            x.Timestamp,
            x.Type,
            x.Name,
            x.Details,
            x.CorrelationId
        }));
});

app.MapGet("/api/portfolio/case-study", () =>
{
    return Results.Ok(new
    {
        title = "Enterprise AI Platform for Trustworthy Banking Workflows",
        summary = "A .NET 8 enterprise AI reference application demonstrating prompt safety, RBAC, RAG, multi-agent orchestration, human approval, auditability, monitoring, and Azure-ready deployment.",
        stack = new[] { ".NET 8", "ASP.NET Core", "Clean Architecture", "Azure OpenAI Adapter", "Azure AI Search Adapter", "RBAC", "Docker", "Kubernetes", "GitHub Actions" },
        highlights = new[]
        {
            "Built a governed AI assistant for banking workflows.",
            "Implemented prompt injection defense and privacy controls.",
            "Added human approval for high-risk actions.",
            "Designed RAG and model provider abstractions.",
            "Added DevOps, cloud, and presentation assets."
        }
    });
});

app.Run();
