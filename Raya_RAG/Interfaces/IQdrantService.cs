using Raya_RAG.Models;

namespace Raya_RAG.Interfaces;

public interface IQdrantService
{
    Task<bool> CheckHealthAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> ListCollectionsAsync(CancellationToken cancellationToken = default);
    Task<IndexResult> IndexContainersAsync(IReadOnlyCollection<ContainerViewItem> containers, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<QdrantSearchResult>> SearchAsync(string query, uint limit = 5, CancellationToken cancellationToken = default);
}
