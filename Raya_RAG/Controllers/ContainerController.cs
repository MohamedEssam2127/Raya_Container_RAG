using Microsoft.AspNetCore.Mvc;
using Raya_RAG.Interfaces;
using Raya_RAG.Models;

namespace Raya_RAG.Controllers;

/// <summary>
/// Endpoints for reading container data from the database.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ContainerController : ControllerBase
{
    private readonly IContainerService _containerService;
    private readonly IQdrantService _qdrantService;

    public ContainerController(IContainerService containerService, IQdrantService qdrantService)
    {
        _containerService = containerService;
        _qdrantService = qdrantService;
    }

    /// <summary>
    /// Returns all containers from the database (500 rows).
    /// Use this to verify that the SQL Server connection and data reading work.
    /// </summary>
    [HttpGet("all")]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var containers = await _containerService.GetAllContainersAsync(cancellationToken);
        return Ok(new { count = containers.Count, data = containers });
    }

    /// <summary>
    /// Returns a single container by its serial number.
    /// </summary>
    [HttpGet("{serial}")]
    public async Task<IActionResult> GetBySerial(string serial, CancellationToken cancellationToken)
    {
        var container = await _containerService.GetContainerBySerialAsync(serial, cancellationToken);

        if (container == null)
            return NotFound(new { message = $"Container '{serial}' not found." });

        return Ok(container);
    }

    /// <summary>
    /// Reads all database rows and indexes them in Qdrant using managed inference.
    /// </summary>
    [HttpPost("index")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var containers = await _containerService.GetAllContainersAsync(cancellationToken);
        var result = await _qdrantService.IndexContainersAsync(containers, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Searches indexed container data using Qdrant managed inference.
    /// </summary>
    [HttpPost("search")]
    public async Task<IActionResult> Search([FromBody] ContainerSearchRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Query))
            return BadRequest(new { message = "Query is required." });

        var results = await _qdrantService.SearchAsync(request.Query, request.Limit, cancellationToken);
        return Ok(new { count = results.Count, results });
    }
}

public sealed record ContainerSearchRequest(string Query, uint Limit = 5);
