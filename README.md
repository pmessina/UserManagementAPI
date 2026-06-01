# User Management API

A modern RESTful API built with .NET 10 for managing user data with comprehensive middleware for authentication, logging, and error handling.

## ✨ Features

- **CRUD Operations**: Complete user management (Create, Read, Update, Delete)
- **Token Authentication**: Secure Bearer token authentication middleware
- **Request Logging**: Automatic logging of all HTTP requests with timing metrics
- **Global Exception Handling**: Consistent JSON error responses
- **Pagination**: Built-in pagination support for large datasets
- **Input Validation**: Comprehensive data validation and business logic checks
- **Health Checks**: Built-in health monitoring endpoints
- **OpenAPI/Scalar**: Interactive API documentation

## 🚀 Quick Start

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- A code editor (Visual Studio 2026, VS Code, or Rider)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/UserManagementAPI.git
   cd UserManagementAPI
   ```

2. **Configure authentication tokens**
   ```bash
   cd UserManagementAPI
   cp appsettings.example.json appsettings.Development.json
   ```

   Edit `appsettings.Development.json` and add your authentication tokens:
   ```json
   {
     "Authentication": {
       "ValidTokens": [
         "your-secret-token-here"
       ]
     }
   }
   ```

3. **Run the application**
   ```bash
   dotnet run
   ```

4. **Access the API**
   - API: `http://localhost:5140`
   - Scalar UI: `http://localhost:5140/scalar/v1`
   - Health Check: `http://localhost:5140/api/health`

## 📚 API Documentation

### Endpoints

#### Public Endpoints (No Authentication)
- `GET /api/health` - Basic health check
- `GET /api/health/detailed` - Detailed health check with database status

#### Protected Endpoints (Bearer Token Required)
- `GET /api/users` - Get all users (paginated)
- `GET /api/users/{id}` - Get user by ID
- `POST /api/users` - Create a new user
- `PUT /api/users/{id}` - Update an existing user
- `DELETE /api/users/{id}` - Delete a user
- `PATCH /api/users/{id}/activate` - Activate a user
- `PATCH /api/users/{id}/deactivate` - Deactivate a user

### Authentication

All protected endpoints require a Bearer token in the Authorization header:

```http
Authorization: Bearer your-token-here
```

### Example Requests

#### Get All Users
```bash
GET http://localhost:5140/api/users?pageNumber=1&pageSize=10
Authorization: Bearer your-token-here
```

#### Create User
```bash
POST http://localhost:5140/api/users
Authorization: Bearer your-token-here
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@example.com",
  "phoneNumber": "+1-555-0123",
  "department": "Engineering",
  "jobTitle": "Software Engineer",
  "hireDate": "2024-01-15"
}
```

## 🏗️ Architecture

### Middleware Pipeline

The application uses a carefully ordered middleware pipeline:

1. **Exception Handling Middleware** - Catches all unhandled exceptions
2. **Token Authentication Middleware** - Validates Bearer tokens
3. **Request Logging Middleware** - Logs all requests and responses

### Project Structure

```
UserManagementAPI/
├── Controllers/         # API controllers
│   ├── UsersController.cs
│   └── HealthController.cs
├── Data/               # Database context
│   └── UserManagementDbContext.cs
├── DTOs/               # Data Transfer Objects
│   ├── CreateUserDto.cs
│   ├── UpdateUserDto.cs
│   └── UserResponseDto.cs
├── Middleware/         # Custom middleware
│   ├── ExceptionHandlingMiddleware.cs
│   ├── TokenAuthenticationMiddleware.cs
│   ├── RequestLoggingMiddleware.cs
│   └── MiddlewareExtensions.cs
├── Models/             # Domain models
│   └── User.cs
├── Repositories/       # Data access layer
│   ├── IUserRepository.cs
│   └── UserRepository.cs
└── Program.cs          # Application entry point
```

## 🔧 Configuration

### Application Settings

Configure the application via `appsettings.json` (production) or `appsettings.Development.json` (development):

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "UserManagementAPI.Middleware": "Information"
    }
  },
  "Authentication": {
    "ValidTokens": [
      "your-token-here"
    ]
  }
}
```

### Environment Variables

You can also configure via environment variables:
- `ASPNETCORE_ENVIRONMENT` - Set to `Development` or `Production`
- `Authentication__ValidTokens__0` - First authentication token
- `Authentication__ValidTokens__1` - Second authentication token

## 🧪 Testing

### Using PowerShell

```powershell
# Health check (no auth)
Invoke-RestMethod -Uri "http://localhost:5140/api/health"

# Get users (with auth)
$headers = @{'Authorization' = 'Bearer your-token-here'}
Invoke-RestMethod -Uri "http://localhost:5140/api/users" -Headers $headers
```

### Using Scalar UI

1. Navigate to `http://localhost:5140/scalar/v1`
2. Click "Authorize" and enter your token
3. Test any endpoint interactively

## 🛡️ Security Features

- ✅ Token-based authentication
- ✅ Input validation and sanitization
- ✅ Email normalization (prevents case-sensitive duplicates)
- ✅ Business logic validation (e.g., hire date cannot be in future)
- ✅ Race condition protection (database constraints)
- ✅ Consistent error responses (no sensitive data leakage)
- ✅ CORS policy (configurable per environment)

## 📊 Features in Detail

### Pagination

All list endpoints support pagination:
- `pageNumber` - Page number (default: 1)
- `pageSize` - Items per page (default: 10, max: 100)

Response headers include:
- `X-Total-Count` - Total number of items
- `X-Page-Number` - Current page
- `X-Page-Size` - Items per page

### Logging

The application logs:
- All incoming requests (method, path, query string)
- All responses (status code, duration)
- Authentication attempts
- Exceptions and errors

### Error Handling

All errors return consistent JSON responses:

```json
{
  "error": "Error type",
  "message": "User-friendly error message",
  "statusCode": 400,
  "timestamp": "2024-01-15T10:30:00Z"
}
```

## 🚀 Deployment

### Production Considerations

1. **Replace Simple Token Authentication** with JWT or OAuth 2.0
2. **Use a Real Database** (SQL Server, PostgreSQL, etc.) instead of in-memory
3. **Enable HTTPS** and configure proper SSL certificates
4. **Set up Structured Logging** (Serilog, Application Insights)
5. **Configure CORS** with actual allowed origins
6. **Add Rate Limiting** to prevent abuse
7. **Enable Health Checks** monitoring
8. **Use Environment Variables** for sensitive configuration

### Docker Support (Coming Soon)

```dockerfile
# Dockerfile coming in future release
```

## 🤝 Contributing

Contributions are welcome! Please see [CONTRIBUTING.md](CONTRIBUTING.md) for details.

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- Built with [ASP.NET Core](https://docs.microsoft.com/aspnet/core/)
- API Documentation powered by [Scalar](https://github.com/ScalarHQ/scalar)
- Entity Framework Core for data access

## 📞 Support

For issues and questions:
- Open an issue on [GitHub Issues](https://github.com/yourusername/UserManagementAPI/issues)
- Check the [Documentation](docs/)

## 📝 Changelog

See [CHANGELOG.md](CHANGELOG.md) for a list of changes.

---

**Note**: This is a demonstration project showcasing modern .NET API development practices. For production use, implement proper authentication (JWT/OAuth), use a persistent database, and follow security best practices outlined in [SECURITY.md](SECURITY.md).
