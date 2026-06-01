# Middleware Implementation Guide

## Overview

This document describes the three custom middleware components implemented for the UserManagementAPI:

1. **ExceptionHandlingMiddleware** - Global exception handling
2. **TokenAuthenticationMiddleware** - Token-based authentication
3. **RequestLoggingMiddleware** - HTTP request/response logging

---

## Middleware Execution Order

**CRITICAL**: Middleware order matters! The middleware executes in the following sequence:

```
Request Flow:
  ↓
1. ExceptionHandlingMiddleware (catches all exceptions)
  ↓
2. TokenAuthenticationMiddleware (validates auth tokens)
  ↓
3. RequestLoggingMiddleware (logs request/response)
  ↓
  Controllers/Endpoints
  ↓
Response Flow
```

### Why This Order?

1. **Exception Handling First**: Catches all unhandled exceptions from subsequent middleware and controllers
2. **Authentication Second**: Validates tokens before any business logic executes
3. **Logging Last**: Logs only authenticated requests (reduces noise in logs)

---

## 1. ExceptionHandlingMiddleware

### Purpose
Catches all unhandled exceptions and returns consistent JSON error responses.

### Features
- ✅ Catches all unhandled exceptions globally
- ✅ Returns consistent JSON error format
- ✅ Logs exceptions with full context
- ✅ Hides sensitive details in production
- ✅ Shows stack traces in development

### Response Format

**Production:**
```json
{
  "error": "Internal server error.",
  "message": "An unexpected error occurred. Please try again later.",
  "statusCode": 500,
  "timestamp": "2024-01-15T10:30:00Z"
}
```

**Development (includes details):**
```json
{
  "error": "Internal server error.",
  "message": "Object reference not set to an instance of an object.",
  "statusCode": 500,
  "timestamp": "2024-01-15T10:30:00Z",
  "details": "   at UserManagementAPI.Controllers.UsersController..."
}
```

### Usage Example
```csharp
// In Program.cs
app.UseExceptionHandling();
```

### Testing
```powershell
# Test by causing an exception (e.g., invalid operation)
$headers = @{
    'Content-Type' = 'application/json'
    'Authorization' = 'Bearer your-token-here'
}
$body = '{ /* invalid data */ }'
Invoke-RestMethod -Uri "http://localhost:5140/api/users" -Method POST -Headers $headers -Body $body
```

---

## 2. TokenAuthenticationMiddleware

### Purpose
Validates authentication tokens from incoming requests and blocks unauthorized access.

### Features
- ✅ Validates Bearer tokens from Authorization header
- ✅ Returns 401 Unauthorized for missing/invalid tokens
- ✅ Configurable valid tokens via appsettings.json
- ✅ Skips authentication for health check and OpenAPI endpoints
- ✅ Consistent JSON error responses

### Token Format
```
Authorization: Bearer <token>
```

### Skipped Endpoints (No Auth Required)
- `/api/health`
- `/api/health/detailed`
- `/openapi/*`
- `/scalar/*`

### Configuration

**appsettings.json:**
```json
{
  "Authentication": {
	"ValidTokens": [
	  "production-token-abc123"
	]
  }
}
```

**appsettings.Development.json:**
```json
{
  "Authentication": {
	"ValidTokens": [
	  "your-dev-token-1",
	  "your-dev-token-2"
	]
  }
}
```

**Note**: This file should never be committed to source control. Use `appsettings.example.json` as a template.

### Error Responses

**Missing Token:**
```json
{
  "error": "Unauthorized",
  "message": "Missing authorization token.",
  "statusCode": 401,
  "timestamp": "2024-01-15T10:30:00Z"
}
```

**Invalid Format:**
```json
{
  "error": "Unauthorized",
  "message": "Invalid authorization header format.",
  "statusCode": 401,
  "timestamp": "2024-01-15T10:30:00Z"
}
```

**Invalid Token:**
```json
{
  "error": "Unauthorized",
  "message": "Invalid or expired token.",
  "statusCode": 401,
  "timestamp": "2024-01-15T10:30:00Z"
}
```

### Usage Examples

**Valid Request:**
```powershell
$headers = @{'Authorization' = 'Bearer your-token-here'}
Invoke-RestMethod -Uri "http://localhost:5140/api/users" -Headers $headers
```

**Invalid Request (no token):**
```powershell
Invoke-RestMethod -Uri "http://localhost:5140/api/users"
# Returns 401 Unauthorized
```

**Health Check (no auth required):**
```powershell
Invoke-RestMethod -Uri "http://localhost:5140/api/health"
# Returns 200 OK without token
```

---

## 3. RequestLoggingMiddleware

### Purpose
Logs all HTTP requests and responses with timing information.

### Features
- ✅ Logs HTTP method, path, and query string
- ✅ Logs response status code
- ✅ Measures request duration
- ✅ Different log levels based on status code (error/warning/info)
- ✅ Structured logging for easy parsing

### Log Format

**Request Log:**
```
[Information] Incoming Request: GET /api/users?pageNumber=1&pageSize=10
```

**Response Log:**
```
[Information] Completed Request: GET /api/users?pageNumber=1&pageSize=10 - Status: 200 - Duration: 45ms
```

### Log Levels by Status Code

| Status Code | Log Level | Example |
|-------------|-----------|---------|
| 200-399 | Information | Successful requests |
| 400-499 | Warning | Client errors (401, 404, etc.) |
| 500-599 | Error | Server errors |

### Sample Logs

**Successful Request:**
```
2024-01-15 10:30:00 [INF] Incoming Request: GET /api/users?pageNumber=1
2024-01-15 10:30:00 [INF] Completed Request: GET /api/users?pageNumber=1 - Status: 200 - Duration: 42ms
```

**Unauthorized Request:**
```
2024-01-15 10:30:05 [INF] Incoming Request: GET /api/users
2024-01-15 10:30:05 [WRN] Missing Authorization header for request: /api/users
2024-01-15 10:30:05 [WRN] Completed Request: GET /api/users - Status: 401 - Duration: 5ms
```

**Error Request:**
```
2024-01-15 10:30:10 [INF] Incoming Request: POST /api/users
2024-01-15 10:30:10 [ERR] Unhandled exception occurred: Database connection failed
2024-01-15 10:30:10 [ERR] Completed Request: POST /api/users - Status: 500 - Duration: 120ms
```

---

## Configuration in Program.cs

```csharp
// 1. Exception handling middleware (FIRST)
app.UseExceptionHandling();

// ... other standard middleware (HTTPS, CORS)

// 2. Authentication middleware (SECOND)
app.UseTokenAuthentication();

// ... authorization

// 3. Request logging middleware (LAST)
app.UseRequestLogging();

app.MapControllers();
```

---

## Testing the Middleware

### 1. Test Exception Handling

**Cause an exception:**
```powershell
# Send invalid data to trigger validation exception
$headers = @{
    'Content-Type' = 'application/json'
    'Authorization' = 'Bearer your-token-here'
}
$body = '{"firstName": ""}' | ConvertTo-Json
Invoke-RestMethod -Uri "http://localhost:5140/api/users" -Method POST -Headers $headers -Body $body
```

**Expected Response:**
- Status: 500
- JSON error response
- Exception logged in console

---

### 2. Test Token Authentication

**Test 1: No Token**
```powershell
Invoke-RestMethod -Uri "http://localhost:5140/api/users"
```
**Expected**: 401 Unauthorized

**Test 2: Invalid Token**
```powershell
$headers = @{'Authorization' = 'Bearer invalid-token'}
Invoke-RestMethod -Uri "http://localhost:5140/api/users" -Headers $headers
```
**Expected**: 401 Unauthorized

**Test 3: Valid Token**
```powershell
$headers = @{'Authorization' = 'Bearer your-token-here'}
Invoke-RestMethod -Uri "http://localhost:5140/api/users" -Headers $headers
```
**Expected**: 200 OK with user data

**Test 4: Health Check (No Auth)**
```powershell
Invoke-RestMethod -Uri "http://localhost:5140/api/health"
```
**Expected**: 200 OK without token

---

### 3. Test Request Logging

**Check Console Output:**
```powershell
# Run the application
dotnet run

# Make a request in another PowerShell window
$headers = @{'Authorization' = 'Bearer your-token-here'}
Invoke-RestMethod -Uri "http://localhost:5140/api/users" -Headers $headers

# Check console for logs:
# [INF] Incoming Request: GET /api/users
# [INF] Completed Request: GET /api/users - Status: 200 - Duration: 45ms
```

---

## Production Considerations

### 1. Token Management

⚠️ **Current Implementation**: Simple token validation from configuration

**For Production, Consider:**
- JWT (JSON Web Tokens) with expiration
- OAuth 2.0 / OpenID Connect
- API Keys with database storage
- Rate limiting per token

### 2. Logging

**Current**: Console logging

**For Production:**
```csharp
// Add structured logging (e.g., Serilog)
builder.Host.UseSerilog((context, config) => 
{
	config
		.ReadFrom.Configuration(context.Configuration)
		.WriteTo.Console()
		.WriteTo.File("logs/api-.txt", rollingInterval: RollingInterval.Day)
		.WriteTo.Seq("http://localhost:5341"); // Optional
});
```

### 3. Security Headers

Add security headers middleware:
```csharp
app.Use(async (context, next) =>
{
	context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
	context.Response.Headers.Add("X-Frame-Options", "DENY");
	context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
	await next();
});
```

### 4. Sensitive Data

⚠️ **Never log:**
- Passwords
- Credit card numbers
- Personal identifiable information (PII)
- Full tokens (log only last 4 characters)

---

## Middleware Flow Diagram

```
┌─────────────────────────────────────────┐
│         Client Request                   │
└──────────────┬──────────────────────────┘
			   │
			   ▼
┌─────────────────────────────────────────┐
│   ExceptionHandlingMiddleware           │
│   • Wraps entire pipeline in try-catch  │
│   • Returns JSON errors for exceptions  │
└──────────────┬──────────────────────────┘
			   │
			   ▼
┌─────────────────────────────────────────┐
│   HTTPS Redirection                      │
└──────────────┬──────────────────────────┘
			   │
			   ▼
┌─────────────────────────────────────────┐
│   CORS Policy                            │
└──────────────┬──────────────────────────┘
			   │
			   ▼
┌─────────────────────────────────────────┐
│   TokenAuthenticationMiddleware         │
│   • Validates Authorization header       │
│   • Returns 401 if invalid               │
│   • Skips health/OpenAPI endpoints       │
└──────────────┬──────────────────────────┘
			   │
			   ▼
┌─────────────────────────────────────────┐
│   Authorization                          │
└──────────────┬──────────────────────────┘
			   │
			   ▼
┌─────────────────────────────────────────┐
│   RequestLoggingMiddleware              │
│   • Logs request details                 │
│   • Measures duration                    │
│   • Logs response status                 │
└──────────────┬──────────────────────────┘
			   │
			   ▼
┌─────────────────────────────────────────┐
│   Controllers / Endpoints                │
│   • Business logic                       │
│   • Database operations                  │
└──────────────┬──────────────────────────┘
			   │
			   ▼
┌─────────────────────────────────────────┐
│         Response to Client               │
└─────────────────────────────────────────┘
```

---

## Troubleshooting

### Issue: 401 Unauthorized on all requests

**Solution**:
1. Check Authorization header is included
2. Verify token format: `Bearer <token>`
3. Check token matches one in appsettings.json
4. Verify appsettings.Development.json is loaded in dev environment

### Issue: Middleware not executing

**Solution**:
1. Check middleware order in Program.cs
2. Ensure `app.Use*()` calls are before `app.MapControllers()`
3. Verify middleware is registered correctly

### Issue: Exceptions not being caught

**Solution**:
1. Ensure `UseExceptionHandling()` is FIRST in pipeline
2. Check logs for any errors in middleware itself
3. Verify exception is thrown after middleware registration

---

## Summary

✅ **Implemented:**
- Exception handling with consistent JSON responses
- Token-based authentication with configurable tokens
- Request/response logging with timing

✅ **Middleware Order:**
1. Exception Handling
2. Authentication
3. Logging

✅ **Best Practices:**
- Environment-specific error details
- Structured logging
- Skipped auth for health endpoints
- Proper status codes
- Comprehensive documentation

✅ **Ready for Production** (with recommended enhancements)
