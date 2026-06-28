using JDhunt.Application.DTOs;
using JDhunt.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JDhunt.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class JobsController : ControllerBase
{
    private readonly IJobService _jobService;
    private readonly ILogger<JobsController> _logger;

    public JobsController(IJobService jobService, ILogger<JobsController> logger)
    {
        _jobService = jobService;
        _logger = logger;
    }

    /// <summary>
    /// Analyzes a job description and generates recruiter outreach content.
    /// </summary>
    [HttpPost("generate")]
    [ProducesResponseType(typeof(GenerateJobResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<GenerateJobResponse>> Generate(
        [FromBody] GenerateJobRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _logger.LogInformation("Received generate request for {Email}", request.RecruiterEmail);

        var result = await _jobService.GenerateApplicationAsync(request, cancellationToken);
        return Ok(result);
    }
}
