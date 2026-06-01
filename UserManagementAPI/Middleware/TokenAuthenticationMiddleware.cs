using System.Text.Json;

namespace UserManagementAPI.Middleware;

/// <summary>
/// Middleware for validating authentication tokens
/// </summary>
public class TokenAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TokenAuthenticationMiddleware> _logger;
    private readonly IConfiguration _configuration;

    public TokenAuthenticationMiddleware(
        RequestDelegate next, 
        ILogger<TokenAuthenticationMiddleware> logger,
        IConfiguration configuration)
    {
        _next = next;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip authentication for health check and OpenAPI endpoints
        var path = context.Request.Path.Value?.ToLower();
        if (path != null && (
            path.StartsWith("/api/health") || 
            path.StartsWith("/openapi") ||
            path.StartsWith("/scalar")))
        {
            await _next(context);
            return;
        }

        // Extract token from Authorization header
        var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();

        if (string.IsNullOrEmpty(authHeader))
        {
            _logger.LogWarning("Missing Authorization header for request: {Path}", context.Request.Path);
            await ReturnUnauthorizedResponse(context, "Missing authorization token.");
            return;
        }

        // Expecting format: "Bearer <token>"
        if (!authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("Invalid Authorization header format for request: {Path}", context.Request.Path);
            await ReturnUnauthorizedResponse(context, "Invalid authorization header format.");
            return;
        }

        var token = authHeader.Substring("Bearer ".Length).Trim();

        if (string.IsNullOrEmpty(token))
        {
            _logger.LogWarning("Empty token provided for request: {Path}", context.Request.Path);
            await ReturnUnauthorizedResponse(context, "Empty authorization token.");
            return;
        }

        // Validate token
        if (!ValidateToken(token))
        {
            _logger.LogWarning("Invalid token provided for request: {Path}", context.Request.Path);
            await ReturnUnauthorizedResponse(context, "Invalid or expired token.");
            return;
        }

        // Token is valid, proceed to next middleware
        _logger.LogDebug("Token validated successfully for request: {Path}", context.Request.Path);
        await _next(context);
    }

    private bool ValidateToken(string token)
    {
        // Get valid tokens from configuration
        var validTokens = _configuration.GetSection("Authentication:ValidTokens").Get<string[]>();

        if (validTokens == null || validTokens.Length == 0)
        {
            _logger.LogWarning("No valid tokens configured in appsettings.json. All requests will be rejected.");
            return false;
        }

        // Check if token matches any valid token
        return validTokens.Contains(token, StringComparer.Ordinal);
    }

    private async Task ReturnUnauthorizedResponse(HttpContext context, string message)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json";

        var errorResponse = new
        {
            error = "Unauthorized",
            message = message,
            statusCode = 401,
            timestamp = DateTime.UtcNow
        };

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };

        var json = JsonSerializer.Serialize(errorResponse, options);
        await context.Response.WriteAsync(json);
    }
}
