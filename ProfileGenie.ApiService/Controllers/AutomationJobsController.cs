using Microsoft.AspNetCore.Mvc;
using ProfileGenie.Shared.Contracts;
using ProfileGenie.Shared.DTOs;

namespace ProfileGenie.ApiService.Controllers;

/// <summary>
/// API controller for automation job operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AutomationJobsController : ControllerBase
{
    private readonly ILogger<AutomationJobsController> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="AutomationJobsController"/> class.
    /// </summary>
    public AutomationJobsController(ILogger<AutomationJobsController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Gets all automation jobs.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<AutomationJobDto>>>> GetAll()
    {
        _logger.LogInformation("Getting all automation jobs");
        // TODO: Implement service call
        return Ok(ApiResponse<IEnumerable<AutomationJobDto>>.SuccessResponse(new List<AutomationJobDto>()));
    }

    /// <summary>
    /// Gets an automation job by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<AutomationJobDto>>> GetById(Guid id)
    {
        _logger.LogInformation("Getting automation job by ID: {Id}", id);
        // TODO: Implement service call
        return Ok(ApiResponse<AutomationJobDto>.SuccessResponse(new AutomationJobDto()));
    }

    /// <summary>
    /// Gets automation jobs by study application ID.
    /// </summary>
    [HttpGet("by-application/{studyApplicationId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AutomationJobDto>>>> GetByStudyApplication(Guid studyApplicationId)
    {
        _logger.LogInformation("Getting automation jobs for study application: {StudyApplicationId}", studyApplicationId);
        // TODO: Implement service call
        return Ok(ApiResponse<IEnumerable<AutomationJobDto>>.SuccessResponse(new List<AutomationJobDto>()));
    }

    /// <summary>
    /// Cancels an automation job.
    /// </summary>
    [HttpPost("{id}/cancel")]
    public async Task<ActionResult<ApiResponse<bool>>> Cancel(Guid id)
    {
        _logger.LogInformation("Cancelling automation job: {Id}", id);
        // TODO: Implement service call
        return Ok(ApiResponse<bool>.SuccessResponse(true));
    }
}
