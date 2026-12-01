using Microsoft.AspNetCore.Mvc;
using Raya_RAG.Interfaces;

namespace Raya_RAG.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class QdrantController : ControllerBase
{
    private readonly IQdrantService _qdrantService;

    public QdrantController(IQdrantService qdrantService)
    {
        _qdrantService = qdrantService;
    }

    /// <summary>
    /// Health check endpoint to verify Qdrant Cloud connectivity.
    /// </summary>
    [HttpGet("health")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GetHealth(CancellationToken cancellationToken)
    {
        var isHealthy = await _qdrantService.CheckHealthAsync(cancellationToken);
        if (!isHealthy)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                status = "unhealthy",
                service = "qdrant"
            });
        }

        return Ok(new
        {
            status = "ok",
            service = "qdrant"
        });
    }

    /// <summary>
    /// Lists all existing collections in the Qdrant cluster.
    /// </summary>
    [HttpGet("collections")]
    [ProducesResponseType(typeof(IReadOnlyList<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GetCollections(CancellationToken cancellationToken)
    {
        try
        {
            var collections = await _qdrantService.ListCollectionsAsync(cancellationToken);
            return Ok(new
            {
                count = collections.Count,
                collections
            });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                message = "Failed to retrieve collections from Qdrant.",
                detail = ex.Message
            });
        }
    }
}
