namespace Raya_RAG.Models;

public sealed record IndexResult(int RowsRead, int PointsUpserted, string CollectionName);
public sealed record QdrantSearchResult(double Score, string? ContainerSerial, string? Agent, string? ShippingLine, string? ContainerStatus, string? Location, bool InStock, DateTime? ConfirmationDate, string? TextRepresentation);
public sealed record GeminiHealthResult(bool Available, string Model, int StatusCode, string Message);

public sealed record ResponseTimingMs(long GuardMs, long QdrantMs, long LlmMs, long TotalMs);
public sealed record TokenUsage(int InputTokens, int OutputTokens, int ThinkingTokens, int TotalTokens);
public sealed record BotAskResult(
    string Question,
    string Answer,
    string Route,
    int RetrievedCount,
    bool QdrantCalled,
    bool LlmCalled,
    ResponseTimingMs Timing,
    TokenUsage Tokens);
