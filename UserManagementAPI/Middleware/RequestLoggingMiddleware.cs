using System.Diagnostics;

namespace UserManagementAPI.Middleware;

/// <summary>
/// Middleware for logging HTTP requests and responses
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestMethod = context.Request.Method;
        var requestPath = context.Request.Path;
        var requestQueryString = context.Request.QueryString;

        _logger.LogInformation(
            "Incoming Request: {Method} {Path}{QueryString}",
            requestMethod,
            requestPath,
            requestQueryString);

        try
        {
            // Call the next middleware in the pipeline
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            var statusCode = context.Response.StatusCode;
            var elapsedMs = stopwatch.ElapsedMilliseconds;

            var logLevel = statusCode >= 500 ? LogLevel.Error :
                          statusCode >= 400 ? LogLevel.Warning :
                          LogLevel.Information;

            _logger.Log(
                logLevel,
                "Completed Request: {Method} {Path}{QueryString} - Status: {StatusCode} - Duration: {Duration}ms",
                requestMethod,
                requestPath,
                requestQueryString,
                statusCode,
                elapsedMs);
        }
    }
}
