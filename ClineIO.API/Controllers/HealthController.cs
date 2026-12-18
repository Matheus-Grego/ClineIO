using ClineIO.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClineIO.API.Controllers;

[ApiController]
[Route("api/health")]
[AllowAnonymous]
public class HealthController : ControllerBase
{
    private readonly DbContextClineIO _dbContext;

    public HealthController(DbContextClineIO dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>Liveness: a aplicação está de pé.</summary>
    [HttpGet]
    public IActionResult Get() =>
        Ok(new { status = "Healthy", timestamp = DateTime.UtcNow });

    /// <summary>Readiness: a aplicação consegue acessar o banco de dados.</summary>
    [HttpGet("ready")]
    public async Task<IActionResult> Ready(CancellationToken cancellationToken)
    {
        bool canConnect;
        try
        {
            canConnect = await _dbContext.Database.CanConnectAsync(cancellationToken);
        }
        catch
        {
            canConnect = false;
        }

        var body = new
        {
            status = canConnect ? "Healthy" : "Unhealthy",
            checks = new { database = canConnect ? "Healthy" : "Unhealthy" },
            timestamp = DateTime.UtcNow
        };

        return canConnect ? Ok(body) : StatusCode(StatusCodes.Status503ServiceUnavailable, body);
    }
}
