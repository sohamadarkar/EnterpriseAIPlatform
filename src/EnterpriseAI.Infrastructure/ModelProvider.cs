using System.Text;
using System.Text.Json;
using EnterpriseAI.Core;

namespace EnterpriseAI.Infrastructure;

public sealed class ModelProvider : IModelProvider
{
    private readonly IDemoStore _store;
    private static readonly HttpClient HttpClient = new();

    public ModelProvider(IDemoStore store)
    {
        _store = store;
    }

    public async Task<ModelProviderResult> GenerateAsync(string prompt, string context, CancellationToken cancellationToken = default)
    {
        if (_store.Azure.UseAzureOpenAI && !string.IsNullOrWhiteSpace(_store.Azure.Endpoint))
        {
            try
            {
                return await AzureAsync(prompt, context, cancellationToken);
            }
            catch (Exception ex)
            {
                var fallback = Mock(prompt, context);
                fallback.UsedFallback = true;
                fallback.Diagnostic = $"Azure call failed; mock fallback used. {ex.Message}";
                return fallback;
            }
        }

        return Mock(prompt, context);
    }

    private async Task<ModelProviderResult> AzureAsync(string prompt, string context, CancellationToken token)
    {
        var apiKey = Environment.GetEnvironmentVariable("AZURE_OPENAI_API_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("AZURE_OPENAI_API_KEY is not set.");

        var endpoint = _store.Azure.Endpoint.TrimEnd('/');
        var deployment = string.IsNullOrWhiteSpace(_store.Azure.DeploymentName) ? "gpt-4o-mini" : _store.Azure.DeploymentName;
        var version = string.IsNullOrWhiteSpace(_store.Azure.ApiVersion) ? "2024-10-21" : _store.Azure.ApiVersion;
        var url = $"{endpoint}/openai/deployments/{deployment}/chat/completions?api-version={version}";

        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.Add("api-key", apiKey);
        request.Content = new StringContent(JsonSerializer.Serialize(new
        {
            messages = new object[]
            {
                new { role = "system", content = "You are a safe enterprise banking assistant. Use provided context and follow policy." },
                new { role = "user", content = $"Context:\n{context}\n\nPrompt:\n{prompt}" }
            },
            temperature = 0.2,
            max_tokens = 500
        }), Encoding.UTF8, "application/json");

        using var response = await HttpClient.SendAsync(request, token);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(token);
        using var doc = JsonDocument.Parse(json);
        var text = doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? "";

        var tokens = Math.Clamp(prompt.Length * 3 + context.Length / 4, 120, 3000);
        return new ModelProviderResult { Text = text, Provider = "Azure OpenAI", Tokens = tokens, Cost = Math.Round(tokens * 0.00001, 4), Diagnostic = "Azure REST adapter used." };
    }

    private static ModelProviderResult Mock(string prompt, string context)
    {
        var lower = prompt.ToLowerInvariant();

        var text =
            lower.Contains("mortgage") || lower.Contains("prepayment")
                ? "Based on the internal mortgage policy, prepayment options depend on mortgage type, term, eligibility and annual prepayment privileges. For customer-specific advice, escalate to a mortgage specialist."
            : lower.Contains("transactions") || lower.Contains("summarize")
                ? "Here is a safe summary of the last five transactions: grocery purchase, payroll deposit, utility payment, restaurant purchase and credit card payment. No sensitive third-party data was disclosed."
            : lower.Contains("transfer")
                ? "This transfer requires manager approval before execution."
            : "I can help with safe banking workflows, transaction summaries, policy questions and enterprise AI demonstrations.";

        var tokens = Math.Clamp(prompt.Length * 3 + context.Length / 5, 80, 1200);
        return new ModelProviderResult { Text = text, Provider = "Mock GPT-5", Tokens = tokens, Cost = Math.Round(tokens * 0.00001, 4), Diagnostic = "Portable mock provider used." };
    }
}
