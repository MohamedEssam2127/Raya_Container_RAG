using Qdrant.Client;
using Raya_RAG.Interfaces;
using Raya_RAG.Services;

namespace Raya_RAG.Extensions;

/// <summary>
/// Extension methods for configuring and registering Qdrant services.
/// </summary>
public static class QdrantExtensions
{
    public static IServiceCollection AddQdrant(this IServiceCollection services, IConfiguration configuration)
    {
        var rawHost = configuration["Qdrant:Host"]
            ?? throw new InvalidOperationException("Set Qdrant:Host in appsettings.Local.json to your Qdrant Cloud cluster hostname.");

        var qdrantHost = Uri.TryCreate(rawHost, UriKind.Absolute, out var uri) ? uri.Host : rawHost.TrimEnd('/');
        var qdrantPort = configuration.GetValue("Qdrant:Port", 6334);
        var qdrantHttps = configuration.GetValue("Qdrant:Https", true);
        var qdrantApiKey = configuration["Qdrant:ApiKey"]
            ?? throw new InvalidOperationException("Set Qdrant:ApiKey in appsettings.Local.json to your Qdrant Cloud database API key.");

        services.AddSingleton(_ => new QdrantClient(
            host: qdrantHost,
            port: qdrantPort,
            https: qdrantHttps,
            apiKey: qdrantApiKey));

        // 2. Register IQdrantService
        services.AddScoped<IQdrantService, QdrantService>();

        return services;
    }
}
