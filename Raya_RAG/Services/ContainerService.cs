using Microsoft.EntityFrameworkCore;
using Raya_RAG.Data;
using Raya_RAG.Interfaces;
using Raya_RAG.Models;

namespace Raya_RAG.Services;

/// <summary>
/// Reads container data from SQL Server using EF Core.
/// </summary>
public class ContainerService : IContainerService
{
    private readonly RayaRagDbContext _db;

    public ContainerService(RayaRagDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Returns all rows from dbo.Containers.
    /// </summary>
    public async Task<List<ContainerViewItem>> GetAllContainersAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Containers.AsNoTracking().ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Finds a single container by its serial number.
    /// Returns null if not found.
    /// </summary>
    public async Task<ContainerViewItem?> GetContainerBySerialAsync(string serial, CancellationToken cancellationToken = default)
    {
        return await _db.Containers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.ContainerSerial == serial, cancellationToken);
    }
}
