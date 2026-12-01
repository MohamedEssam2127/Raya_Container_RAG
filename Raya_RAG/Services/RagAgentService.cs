using Microsoft.SemanticKernel;
using Raya_RAG.Interfaces;
using Raya_RAG.Models;
using Raya_RAG.Prompts;
using System.Text;

namespace Raya_RAG.Services;

/// <summary>
/// Orchestrates retrieval from Qdrant and answer generation through Gemini.
/// </summary>
public sealed class RagAgentService : IRagAgentService
{
    private readonly IQdrantService _qdrantService;
    private readonly Kernel _kernel;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public RagAgentService(
        IQdrantService qdrantService,
        Kernel kernel,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _qdrantService = qdrantService;
        _kernel = kernel;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    /// <summary>
    /// Sends a minimal request directly to Gemini to verify the model and API key.
    /// This request deliberately has no RAG context or system instruction.
    /// </summary>
    public async Task<GeminiHealthResult> TestGeminiAsync(CancellationToken cancellationToken = default)
    {
        var apiKey = GetGeminiApiKey();
        var model = GetGeminiModel();
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{Uri.EscapeDataString(model)}:generateContent";

        using var request = new HttpRequestMessage(HttpMethod.Post, url);

        // Gemini expects the API key in this header, matching the working test API.
        request.Headers.TryAddWithoutValidation("x-goog-api-key", apiKey);
        request.Content = JsonContent.Create(new
        {
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[] { new { text = "Reply with OK." } }
                }
            }
        });

        var client = _httpClientFactory.CreateClient();
        using var response = await client.SendAsync(request, cancellationToken);
        return new GeminiHealthResult(
            response.IsSuccessStatusCode,
            model,
            (int)response.StatusCode,
            response.IsSuccessStatusCode ? "Gemini is reachable." : "Gemini request failed.");
    }

    private string GetGeminiApiKey() =>
        _configuration["Gemini:ApiKey"]
        ?? _configuration["GEMINI_API_KEY"]
        ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY")
        ?? throw new InvalidOperationException("Gemini API key is not configured.");

    private string GetGeminiModel() =>
        _configuration["Gemini:ModelId"]
        ?? _configuration["Gemini:Model"]
        ?? Environment.GetEnvironmentVariable("GEMINI_MODEL_ID")
        ?? "gemini-3.5-flash-lite";

    public async Task<string> AskAsync(string question, CancellationToken cancellationToken = default)
    {
        // Retrieval happens before Gemini is called. Gemini receives only the
        // relevant container payloads, so the answer stays grounded in Qdrant.
        var results = await _qdrantService.SearchAsync(question, 5, cancellationToken);
        var context = BuildContext(results);

        var prompt = ContainerRagPrompt.Build(question, context);

        var result = await _kernel.InvokePromptAsync(prompt, cancellationToken: cancellationToken);
        return result.ToString().Trim();
    }

    private static string BuildContext(IReadOnlyList<QdrantSearchResult> results)
    {
        if (results.Count == 0)
            return "No container records were retrieved.";

        var builder = new StringBuilder();
        foreach (var result in results)
        {
            builder.AppendLine($"Similarity score: {result.Score:F4}");
            builder.AppendLine($"ContainerSerial: {result.ContainerSerial ?? "not recorded"}");
            builder.AppendLine($"Agent: {result.Agent ?? "not recorded"}");
            builder.AppendLine($"ShippingLine: {result.ShippingLine ?? "not recorded"}");
            builder.AppendLine($"ContainerStatus: {result.ContainerStatus ?? "not recorded"}");
            builder.AppendLine($"Location: {result.Location ?? "not recorded"}");
            builder.AppendLine($"InStock: {result.InStock}");
            builder.AppendLine($"ConfirmationDate: {result.ConfirmationDate?.ToString("O") ?? "not recorded"}");
            builder.AppendLine();
        }

        return builder.ToString();
    }
}

