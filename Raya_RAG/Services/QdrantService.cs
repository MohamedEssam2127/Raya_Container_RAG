using Qdrant.Client;
using Qdrant.Client.Grpc;
using Raya_RAG.Interfaces;
using Raya_RAG.Models;
using System.Security.Cryptography;
using System.Text;

namespace Raya_RAG.Services;

/// <summary>
/// Service encapsulating all communication and logic for Qdrant vector database.
/// </summary>
public class QdrantService : IQdrantService
{
    private const string CollectionName = "Container_collection";
    private const string EmbeddingModel = "intfloat/multilingual-e5-small";
    private const ulong VectorSize = 384;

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
            // Listing collections is a lightweight call that confirms the API key,
            // network connection, and Qdrant cluster are all working.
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

    public async Task<IndexResult> IndexContainersAsync(
        IReadOnlyCollection<ContainerViewItem> containers,
        CancellationToken cancellationToken = default)
    {
        // Create the collection only when it does not already exist.
        // This method never deletes an existing collection or its points.
        await EnsureCollectionAsync(cancellationToken);

        var points = containers.Select(container =>
        {
            // Convert SQL NULL, the text value "NULL", and whitespace to null.
            var location = NormalizeLocation(container.Location);

            // This human-readable text is what the embedding model understands.
            var text = BuildText(container, location);

            return new PointStruct
            {
                // The same serial always produces the same ID. Re-indexing a
                // container therefore updates it instead of creating a duplicate.
                Id = CreateDeterministicId(container.ContainerSerial),

                // Qdrant creates the vector on the server during upsert.
                // "passage:" is the recommended E5 prefix for stored documents.
                Vectors = new Document
                {
                    Model = EmbeddingModel,
                    Text = $"passage: {text}"
                },

                // Payload contains the original business data so search results
                // can be explained without querying SQL again.
                Payload =
                {
                    ["container_serial"] = container.ContainerSerial,
                    ["agent"] = container.Agent ?? string.Empty,
                    ["shipping_line"] = container.ShippingLine ?? string.Empty,
                    ["container_status"] = container.ContainerStatus ?? string.Empty,
                    ["location"] = location ?? string.Empty,
                    ["location_recorded"] = location is not null,
                    ["in_stock"] = container.InStock,
                    ["confirmation_date"] = container.ConfirmationDate?.ToString("O") ?? string.Empty,
                    ["text_representation"] = text
                }
            };
        }).ToList();

        if (points.Count > 0)
            // wait:true makes the endpoint wait until Qdrant acknowledges the upsert.
            await _client.UpsertAsync(CollectionName, points, wait: true, cancellationToken: cancellationToken);

        return new IndexResult(containers.Count, points.Count, CollectionName);
    }

    public async Task<IReadOnlyList<QdrantSearchResult>> SearchAsync(
        string query,
        uint limit = 5,
        CancellationToken cancellationToken = default)
    {
        //////  can we Cancel this request if it takes too long? 
        //await EnsureCollectionAsync(cancellationToken);

        var points = await _client.QueryAsync(
            collectionName: CollectionName,
            // Qdrant generates the query vector from this text, then performs
            // cosine-similarity search against the stored container vectors.
            // "query:" is the recommended E5 prefix for user questions.
            query: new Document { Model = EmbeddingModel, Text = $"query: {query}" },
            limit: limit,
            cancellationToken: cancellationToken);

        // Convert Qdrant payload values into the API response model.
        return points.Select(point => new QdrantSearchResult(
            point.Score,
            GetString(point.Payload, "container_serial"),
            GetString(point.Payload, "agent"),
            GetString(point.Payload, "shipping_line"),
            GetString(point.Payload, "container_status"),
            GetString(point.Payload, "location"),
            GetBool(point.Payload, "in_stock"),
            GetDateTime(point.Payload, "confirmation_date"),
            GetString(point.Payload, "text_representation"))).ToList();
    }

    private async Task EnsureCollectionAsync(CancellationToken cancellationToken)
    {
        var collections = await _client.ListCollectionsAsync(cancellationToken);
        if (!collections.Contains(CollectionName, StringComparer.Ordinal))
        {
            // Cosine distance is appropriate for normalized text embeddings.
            await _client.CreateCollectionAsync(
                CollectionName,
                new VectorParams { Size = VectorSize, Distance = Distance.Cosine },
                cancellationToken: cancellationToken);
        }
    }

    private static string BuildText(ContainerViewItem item, string? location) =>
        // Keep all seven database fields in one searchable sentence. Missing
        // values are written explicitly so the embedding contains that context.
        $"Container serial {item.ContainerSerial} managed by agent {item.Agent ?? "not recorded"} " +
        $"for shipping line {item.ShippingLine ?? "not recorded"}. Current status: " +
        $"{item.ContainerStatus ?? "not recorded"}. In stock: {(item.InStock ? "Yes" : "No")}. " +
        $"Location: {location ?? "Not registered in system"}. " +
        $"Confirmed on {item.ConfirmationDate?.ToString("O") ?? "not recorded"}.";

    private static string? NormalizeLocation(string? location) =>
        // The database contains both real SQL NULL and the literal string "NULL".
        string.IsNullOrWhiteSpace(location) ||
        string.Equals(location.Trim(), "NULL", StringComparison.OrdinalIgnoreCase) ? null : location.Trim();

    private static Guid CreateDeterministicId(string serial)
    {
        // SHA-256 gives a stable value for the serial. The first 16 bytes are
        // formatted as a UUID so Qdrant can use it as the point ID.
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(serial.Trim().ToUpperInvariant()));
        var guidBytes = bytes[..16];
        guidBytes[6] = (byte)((guidBytes[6] & 0x0F) | 0x50);
        guidBytes[8] = (byte)((guidBytes[8] & 0x3F) | 0x80);
        return new Guid(guidBytes);
    }

    private static string? GetString(IReadOnlyDictionary<string, Value> payload, string key) =>
        // Qdrant payloads are typed values; safely return null when a key is absent.
        payload.TryGetValue(key, out var value) ? value.StringValue : null;

    private static bool GetBool(IReadOnlyDictionary<string, Value> payload, string key) =>
        payload.TryGetValue(key, out var value) && value.BoolValue;

    private static DateTime? GetDateTime(IReadOnlyDictionary<string, Value> payload, string key) =>
        DateTime.TryParse(GetString(payload, key), out var value) ? value : null;
}
