using Microsoft.AspNetCore.Mvc;
using Raya_RAG.Interfaces;
using Raya_RAG.Models;

namespace Raya_RAG.Controllers;

[ApiController]
[Route("api/bot")]
public sealed class BotController : ControllerBase
{
    private readonly IRagAgentService _agent;

    public BotController(IRagAgentService agent)
    {
        _agent = agent;
    }

    /// <summary>
    /// Verifies Gemini connectivity using a minimal request without RAG instructions.
    /// </summary>
    [HttpGet("health")]
    public async Task<IActionResult> Health(CancellationToken cancellationToken)
    {
        try
        {
            var result = await _agent.TestGeminiAsync(cancellationToken);
            return result.Available ? Ok(result) : StatusCode(503, result);
        }
        catch (Exception ex)
        {
            return StatusCode(503, new
            {
                available = false,
                message = ex.Message
            });
        }
    }

    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromBody] BotQuestionRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
            return BadRequest(new { message = "Question is required." });

        var answer = await _agent.AskAsync(request.Question, cancellationToken);
        return Ok(new { question = request.Question, answer });
    }
}

public sealed record BotQuestionRequest(string Question);
