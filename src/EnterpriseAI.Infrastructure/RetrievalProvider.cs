using EnterpriseAI.Core;

namespace EnterpriseAI.Infrastructure;

public sealed class RetrievalProvider : IRetrievalProvider
{
    private readonly IDemoStore _store;

    public RetrievalProvider(IDemoStore store)
    {
        _store = store;
    }

    public object GetStatus() => new
    {
        provider = _store.Search.UseAzureAISearch ? "Azure AI Search ready adapter" : "Local chunk retrieval",
        azureSearchEnabled = _store.Search.UseAzureAISearch,
        endpointConfigured = !string.IsNullOrWhiteSpace(_store.Search.Endpoint),
        indexName = _store.Search.IndexName,
        mode = _store.Search.UseAzureAISearch ? "Azure-ready with local fallback" : "Portable local retrieval"
    };

    public IEnumerable<DocumentChunk> GetChunks()
    {
        return _store.Documents.SelectMany(d =>
            Split(d.Content, 240).Select((text, index) => new DocumentChunk
            {
                Id = $"{d.Id}-CHUNK-{index + 1}",
                DocumentId = d.Id,
                Title = d.Title,
                Category = d.Category,
                ChunkIndex = index + 1,
                Text = text,
                TokenEstimate = Math.Max(1, text.Length / 4)
            }));
    }

    public IEnumerable<RetrievalResult> Search(string query, int topK = 5)
    {
        var tokens = (query ?? "").ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return GetChunks()
            .Select(c =>
            {
                var haystack = $"{c.Title} {c.Category} {c.Text}".ToLowerInvariant();
                var score = tokens.Sum(t =>
                    (c.Title.ToLowerInvariant().Contains(t) ? 35 : 0) +
                    (c.Category.ToLowerInvariant().Contains(t) ? 20 : 0) +
                    (haystack.Contains(t) ? 10 : 0));

                return new RetrievalResult
                {
                    DocumentId = c.DocumentId,
                    Title = c.Title,
                    Category = c.Category,
                    ChunkIndex = c.ChunkIndex,
                    Text = c.Text,
                    Score = score,
                    Citation = $"{c.Title} / chunk {c.ChunkIndex}",
                    Reason = score > 0 ? "Matched query terms in title, category or chunk text." : "No match."
                };
            })
            .Where(r => r.Score > 0)
            .OrderByDescending(r => r.Score)
            .Take(topK);
    }

    private static IEnumerable<string> Split(string text, int size)
    {
        if (string.IsNullOrWhiteSpace(text))
            yield break;

        for (var i = 0; i < text.Length; i += size)
            yield return text.Substring(i, Math.Min(size, text.Length - i));
    }
}
