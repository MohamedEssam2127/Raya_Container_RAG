using Microsoft.AspNetCore.Mvc;
using Raya_RAG.Services;

namespace Raya_RAG.Controllers;

/// <summary>
/// Endpoints for reading container data from the database.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ContainerController : ControllerBase
{
    private readonly IContainerService _containerService;

    public ContainerController(IContainerService containerService)
    {
        _containerService = containerService;
    }

    /// <summary>
    /// Returns all containers from the database (500 rows).
    /// Use this to verify that the SQL Server connection and data reading work.
    /// </summary>
    [HttpGet("all")]
    public async Task<IActionResult> GetAll()
    {
        var containers = await _containerService.GetAllContainersAsync();
        return Ok(new { count = containers.Count, data = containers });
    }

    /// <summary>
    /// Returns a single container by its serial number.
    /// </summary>
    [HttpGet("{serial}")]
    public async Task<IActionResult> GetBySerial(string serial)
    {
        var container = await _containerService.GetContainerBySerialAsync(serial);

        if (container == null)
            return NotFound(new { message = $"Container '{serial}' not found." });

        return Ok(container);
    }
}
