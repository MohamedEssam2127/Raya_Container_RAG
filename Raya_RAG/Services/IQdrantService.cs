namespace Raya_RAG.Services;

/// <summary>
/// Interface defining operations performed against the Qdrant vector database.
/// </summary>
public interface IQdrantService
{
    /// <summary>
    /// Checks connectivity to the Qdrant cluster.
    /// </summary>
    Task<bool> CheckHealthAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists all existing collections in the cluster.
    /// </summary>
    Task<IReadOnlyList<string>> ListCollectionsAsync(CancellationToken cancellationToken = default);
}
