using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.Google;
using Raya_RAG.Interfaces;
using Raya_RAG.Services;

namespace Raya_RAG.Extensions;

#pragma warning disable SKEXP0070

/// <summary>
/// Registers Gemini through Semantic Kernel and the container RAG agent.
/// </summary>
public static class GeminiExtensions
{
    public static IServiceCollection AddGeminiAgent(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddHttpClient();

        // Read the key from configuration or an environment variable.
        // The real key should not be committed to source control.
        var geminiApiKey = configuration["Gemini:ApiKey"]
            ?? configuration["GEMINI_API_KEY"]
            ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY")
            ?? throw new InvalidOperationException(
                "Set Gemini:ApiKey or GEMINI_API_KEY before starting the application.");

        var geminiModel = configuration["Gemini:ModelId"]
            ?? configuration["Gemini:Model"]
            ?? Environment.GetEnvironmentVariable("GEMINI_MODEL_ID")
            ?? "gemini-3.5-flash-lite";

        // Build a Semantic Kernel containing the Google Gemini chat service.
        var kernelBuilder = Kernel.CreateBuilder();
        kernelBuilder.AddGoogleAIGeminiChatCompletion(geminiModel, geminiApiKey);

        services.AddSingleton(kernelBuilder.Build());
        services.AddScoped<IRagAgentService, RagAgentService>();

        return services;
    }
}
