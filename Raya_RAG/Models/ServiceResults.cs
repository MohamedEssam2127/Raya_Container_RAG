namespace Raya_RAG.Models;

public sealed record IndexResult(int RowsRead, int PointsUpserted, string CollectionName);
public sealed record QdrantSearchResult(double Score, string? ContainerSerial, string? Agent, string? ShippingLine, string? ContainerStatus, string? Location, bool InStock, DateTime? ConfirmationDate, string? TextRepresentation);
public sealed record GeminiHealthResult(bool Available, string Model, int StatusCode, string Message);
