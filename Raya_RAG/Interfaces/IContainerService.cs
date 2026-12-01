using Raya_RAG.Models;

namespace Raya_RAG.Interfaces;

public interface IContainerService
{
    Task<List<ContainerViewItem>> GetAllContainersAsync(CancellationToken cancellationToken = default);
    Task<ContainerViewItem?> GetContainerBySerialAsync(string serial, CancellationToken cancellationToken = default);
}
