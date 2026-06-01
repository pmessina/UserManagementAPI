using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Data;

namespace UserManagementAPI.Controllers;

/// <summary>
/// Health check endpoint for monitoring API availability
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly UserManagementDbContext _context;
    private readonly ILogger<HealthController> _logger;

    public HealthController(UserManagementDbContext context, ILogger<HealthController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Basic health check endpoint
    /// </summary>
    /// <returns>Health status</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetHealth()
    {
        return Ok(new
        {
            status = "Healthy",
            timestamp = DateTime.UtcNow,
            service = "UserManagementAPI"
        });
    }

    /// <summary>
    /// Detailed health check including database connectivity
    /// </summary>
    /// <returns>Detailed health status</returns>
    [HttpGet("detailed")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GetDetailedHealth()
    {
        var healthDetails = new
        {
            status = "Healthy",
            timestamp = DateTime.UtcNow,
            service = "UserManagementAPI",
            checks = new
            {
                database = "Unknown"
            }
        };

        try
        {
            // Test database connectivity
            await _context.Database.CanConnectAsync();

            return Ok(new
            {
                status = "Healthy",
                timestamp = DateTime.UtcNow,
                service = "UserManagementAPI",
                checks = new
                {
                    database = "Healthy"
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Health check failed");

            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                status = "Unhealthy",
                timestamp = DateTime.UtcNow,
                service = "UserManagementAPI",
                checks = new
                {
                    database = "Unhealthy"
                },
                error = "Database connection failed"
            });
        }
    }
}
