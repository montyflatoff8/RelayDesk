using Microsoft.AspNetCore.Mvc;

namespace Relaydesk.Api.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    private readonly ILogger<HealthController> _logger;

    public HealthController(ILogger<HealthController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<HealthResponse> Get()
    {
        _logger.LogInformation("Health check requested");

        return Ok(new HealthResponse("Healthy"));
    }
}
