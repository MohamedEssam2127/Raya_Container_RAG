using Raya_RAG.Models;

namespace Raya_RAG.Services;

/// <summary>
/// Service for reading container data from the database.
/// </summary>
public interface IContainerService
{
    /// <summary>
    /// Gets all containers from the database.
    /// </summary>
    Task<List<ContainerViewItem>> GetAllContainersAsync();

    /// <summary>
    /// Gets a single container by its serial number (primary key).
    /// </summary>
    Task<ContainerViewItem?> GetContainerBySerialAsync(string serial);
}
