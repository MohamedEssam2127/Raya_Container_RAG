using Microsoft.EntityFrameworkCore;
using Raya_RAG.Models;

namespace Raya_RAG.Data;

/// <summary>
/// EF Core DbContext for the Raya_Rag database.
/// Only reads data — no migrations needed (table already exists).
/// </summary>
public class RayaRagDbContext : DbContext
{
    public RayaRagDbContext(DbContextOptions<RayaRagDbContext> options) : base(options) { }

    /// <summary>
    /// Maps to dbo.Containers table (500 rows).
    /// </summary>
    public DbSet<ContainerViewItem> Containers { get; set; }
}
