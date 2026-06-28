using JDhunt.Application.DTOs;
using JDhunt.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JDhunt.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ApplicationsController : ControllerBase
{
    private readonly IApplicationHistoryService _historyService;
    private readonly ILogger<ApplicationsController> _logger;

    public ApplicationsController(
        IApplicationHistoryService historyService,
        ILogger<ApplicationsController> logger)
    {
        _historyService = historyService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ApplicationSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ApplicationSummaryDto>>> GetAll(CancellationToken cancellationToken)
    {
        var applications = await _historyService.GetAllAsync(cancellationToken);
        return Ok(applications);
    }

    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(DashboardStatsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardStatsDto>> GetDashboard(CancellationToken cancellationToken)
    {
        var stats = await _historyService.GetDashboardStatsAsync(cancellationToken);
        return Ok(stats);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApplicationDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApplicationDetailDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var application = await _historyService.GetByIdAsync(id, cancellationToken);

        if (application is null)
        {
            return NotFound(new { error = $"Application '{id}' was not found." });
        }

        return Ok(application);
    }

    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(
        Guid id,
        [FromBody] UpdateApplicationStatusRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            await _historyService.UpdateStatusAsync(id, request.Status, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await _historyService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }
}
