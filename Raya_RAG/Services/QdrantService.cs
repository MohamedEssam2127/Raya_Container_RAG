using Qdrant.Client;

namespace Raya_RAG.Services;

/// <summary>
/// Service encapsulating all communication and logic for Qdrant vector database.
/// </summary>
public class QdrantService : IQdrantService
{
    private readonly QdrantClient _client;
    private readonly ILogger<QdrantService> _logger;

    public QdrantService(QdrantClient client, ILogger<QdrantService> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<bool> CheckHealthAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _client.ListCollectionsAsync(cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to connect to Qdrant cluster.");
            return false;
        }
    }

    public async Task<IReadOnlyList<string>> ListCollectionsAsync(CancellationToken cancellationToken = default)
    {
        return await _client.ListCollectionsAsync(cancellationToken);
    }
}
