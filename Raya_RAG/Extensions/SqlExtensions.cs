using Microsoft.EntityFrameworkCore;
using Raya_RAG.Data;
using Raya_RAG.Interfaces;
using Raya_RAG.Services;

namespace Raya_RAG.Extensions;

/// <summary>
/// Extension methods for configuring SQL Server and EF Core services.
/// </summary>
public static class SqlExtensions
{
    public static IServiceCollection AddSqlServer(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("RayaRag")
            ?? throw new InvalidOperationException("Set ConnectionStrings:RayaRag in appsettings.Local.json.");

        services.AddDbContext<RayaRagDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IContainerService, ContainerService>();

        return services;
    }
}
