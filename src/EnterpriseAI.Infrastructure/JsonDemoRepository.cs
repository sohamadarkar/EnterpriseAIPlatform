using System.Text.Json;
using EnterpriseAI.Core;

namespace EnterpriseAI.Infrastructure;

public sealed class JsonDemoRepository : IDemoRepository
{
    public string StoragePath { get; } = Path.Combine(AppContext.BaseDirectory, "enterprise-ai-platform-v3.json");

    public PersistedDemoState Load()
    {
        if (!File.Exists(StoragePath))
            return new PersistedDemoState();

        var json = File.ReadAllText(StoragePath);
        return JsonSerializer.Deserialize<PersistedDemoState>(json) ?? new PersistedDemoState();
    }

    public void Save(PersistedDemoState state)
    {
        var json = JsonSerializer.Serialize(state, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(StoragePath, json);
    }
}
