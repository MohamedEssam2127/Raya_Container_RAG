using Raya_RAG.Models;

namespace Raya_RAG.Interfaces;

public interface IRagAgentService
{
    Task<BotAskResult> AskAsync(string question, CancellationToken cancellationToken = default);
    Task<GeminiHealthResult> TestGeminiAsync(CancellationToken cancellationToken = default);
}
