namespace EnterpriseAI.Core;

public interface IDemoRepository
{
    PersistedDemoState Load();
    void Save(PersistedDemoState state);
    string StoragePath { get; }
}

public interface IDemoStore
{
    List<AuditLog> Audit { get; }
    List<ApprovalItem> Approvals { get; }
    List<HistoryItem> History { get; }
    List<DemoScenario> Scenarios { get; }
    List<KnowledgeDocument> Documents { get; }
    List<TelemetryEvent> Telemetry { get; }
    AzureSettings Azure { get; set; }
    SearchSettings Search { get; set; }

    void Log(string category, string prompt, string status, string reason, string correlationId = "");
    void Track(string type, string name, string details, string correlationId = "");
    object GetDashboard();
    void SaveState();
    void LoadState();
}

public interface IAuthorizationService
{
    AuthSession Login(string user, string role);
    AuthSession CurrentSession { get; }
    bool HasPermission(string permission);
    string[] GetPermissions(string role);
}

public interface IModelProvider
{
    Task<ModelProviderResult> GenerateAsync(string prompt, string context, CancellationToken cancellationToken = default);
}

public interface IRetrievalProvider
{
    IEnumerable<RetrievalResult> Search(string query, int topK = 5);
    IEnumerable<DocumentChunk> GetChunks();
    object GetStatus();
}

public interface IAgentOrchestrator
{
    Task<ChatResponse> ProcessAsync(string prompt, string correlationId = "");
}
