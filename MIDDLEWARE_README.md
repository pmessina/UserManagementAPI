# Middleware Quick Reference

## 🚀 Quick Start

### 1. Configure Authentication

Copy the example configuration:
```bash
cd UserManagementAPI
cp appsettings.example.json appsettings.Development.json
```

Edit `appsettings.Development.json` and add your tokens:
```json
{
  "Authentication": {
    "ValidTokens": ["your-secret-token"]
  }
}
```

### 2. Run the API
```bash
dotnet run
```

The API will start at `http://localhost:5140` (or the port specified in your launch settings).

### 3. Test with PowerShell

**Health Check (No Auth):**
```powershell
Invoke-RestMethod -Uri "http://localhost:5140/api/health"
```

**Get Users (With Auth):**
```powershell
$headers = @{'Authorization' = 'Bearer your-token-here'}
Invoke-RestMethod -Uri "http://localhost:5140/api/users" -Headers $headers
```

**Get Users (No Auth - Returns 401):**
```powershell
Invoke-RestMethod -Uri "http://localhost:5140/api/users"
```

---

## 📋 Authentication Configuration

Configure tokens in `appsettings.Development.json`:

```json
{
  "Authentication": {
    "ValidTokens": [
      "your-token-1",
      "your-token-2"
    ]
  }
}
```

**Note**: Never commit `appsettings.Development.json` to source control!

---

## 🔧 Middleware Components

| Middleware | Purpose | Position |
|------------|---------|----------|
| `ExceptionHandlingMiddleware` | Global error handling | 1st (catches all) |
| `TokenAuthenticationMiddleware` | Token validation | 2nd (before business logic) |
| `RequestLoggingMiddleware` | Request/response logging | 3rd (logs everything) |

---

## 📝 Example Requests

### GET Users (Paginated)
```powershell
$headers = @{'Authorization' = 'Bearer your-token'}
Invoke-RestMethod -Uri "http://localhost:5140/api/users?pageNumber=1&pageSize=10" -Headers $headers
```

### GET User by ID
```powershell
$headers = @{'Authorization' = 'Bearer your-token'}
Invoke-RestMethod -Uri "http://localhost:5140/api/users/1" -Headers $headers
```

### POST Create User
```powershell
$headers = @{
	'Authorization' = 'Bearer your-token'
	'Content-Type' = 'application/json'
}
$body = @{
	firstName = "John"
	lastName = "Smith"
	email = "john.smith@example.com"
	phoneNumber = "+1-555-0123"
	department = "Engineering"
	jobTitle = "Software Engineer"
	hireDate = "2024-01-15"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5140/api/users" -Method POST -Headers $headers -Body $body
```

### PUT Update User
```powershell
$headers = @{
	'Authorization' = 'Bearer your-token'
	'Content-Type' = 'application/json'
}
$body = @{
	department = "Management"
	jobTitle = "Engineering Manager"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5140/api/users/1" -Method PUT -Headers $headers -Body $body
```

---

## ⚠️ Common Error Responses

### 401 Unauthorized (No Token)
```json
{
  "error": "Unauthorized",
  "message": "Missing authorization token.",
  "statusCode": 401,
  "timestamp": "2024-01-15T10:30:00Z"
}
```

### 401 Unauthorized (Invalid Token)
```json
{
  "error": "Unauthorized",
  "message": "Invalid or expired token.",
  "statusCode": 401,
  "timestamp": "2024-01-15T10:30:00Z"
}
```

### 500 Internal Server Error
```json
{
  "error": "Internal server error.",
  "message": "An unexpected error occurred. Please try again later.",
  "statusCode": 500,
  "timestamp": "2024-01-15T10:30:00Z"
}
```

---

## 🔍 Monitoring Logs

Watch the console output for:

**Request Logging:**
```
[INF] Incoming Request: GET /api/users?pageNumber=1
[INF] Completed Request: GET /api/users?pageNumber=1 - Status: 200 - Duration: 42ms
```

**Authentication Warnings:**
```
[WRN] Missing Authorization header for request: /api/users
[WRN] Invalid token provided for request: /api/users
```

**Exception Handling:**
```
[ERR] Unhandled exception occurred: Database connection failed
```

---

## 📚 Full Documentation

See `MIDDLEWARE_IMPLEMENTATION_GUIDE.md` for complete documentation.

---

## 🛠️ Configuration

### Add Valid Tokens

**appsettings.Development.json:**
```json
{
  "Authentication": {
	"ValidTokens": [
	  "your-token-here"
	]
  }
}
```

### Update CORS Origins

**Program.cs:**
```csharp
policy.WithOrigins("https://yourfrontend.com")
```

---

## ✅ Middleware Features

- ✅ Global exception handling
- ✅ Consistent JSON error responses
- ✅ Token-based authentication
- ✅ 401 Unauthorized for invalid tokens
- ✅ Request/response logging with timing
- ✅ Performance metrics
- ✅ Health check endpoints (no auth required)
- ✅ Development vs Production error details
- ✅ Structured logging

---

## 🎯 Next Steps

1. **Production**: Replace simple tokens with JWT
2. **Security**: Add rate limiting
3. **Monitoring**: Integrate with Serilog/Application Insights
4. **Caching**: Add response caching middleware
5. **Compression**: Enable response compression
