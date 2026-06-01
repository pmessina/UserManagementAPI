# TechHive User Management API

A comprehensive RESTful API for managing user records for HR and IT departments at TechHive Solutions.

## 🚀 Features

- **Full CRUD Operations**: Create, Read, Update, and Delete users
- **Data Validation**: Input validation using Data Annotations
- **In-Memory Database**: Entity Framework Core with seeded test data
- **Repository Pattern**: Clean separation of concerns
- **OpenAPI/Scalar Documentation**: Interactive API documentation
- **CORS Support**: Cross-origin resource sharing enabled
- **Logging**: Built-in logging for all operations
- **Soft Delete**: Deactivate/Activate users without permanent deletion

## 🛠️ Technologies

- **.NET 10**
- **ASP.NET Core Web API**
- **Entity Framework Core (In-Memory)**
- **Scalar** (Modern OpenAPI UI)
- **Repository Pattern**

## 📦 Getting Started

### Prerequisites

- .NET 10 SDK
- Visual Studio 2026 or VS Code

### Running the API

1. **Restore packages:**
   ```bash
   dotnet restore
   ```

2. **Build the project:**
   ```bash
   dotnet build
   ```

3. **Run the API:**
   ```bash
   dotnet run
   ```

4. **Access the API Documentation:**
   - Open your browser and navigate to: `https://localhost:<port>/scalar/v1`
   - The Scalar UI provides an interactive interface to test all endpoints

## 📋 API Endpoints

### Users

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/users` | Get all active users |
| `GET` | `/api/users?includeInactive=true` | Get all users including inactive |
| `GET` | `/api/users/{id}` | Get a specific user by ID |
| `POST` | `/api/users` | Create a new user |
| `PUT` | `/api/users/{id}` | Update an existing user |
| `DELETE` | `/api/users/{id}` | Delete a user permanently |
| `PATCH` | `/api/users/{id}/deactivate` | Deactivate a user (soft delete) |
| `PATCH` | `/api/users/{id}/activate` | Activate a user |

## 📝 Sample Requests

### Create User (POST)

```json
{
  "firstName": "Sarah",
  "lastName": "Williams",
  "email": "sarah.williams@techhive.com",
  "phoneNumber": "+1-555-0103",
  "department": "Marketing",
  "jobTitle": "Marketing Director",
  "hireDate": "2024-01-15"
}
```

### Update User (PUT)

```json
{
  "firstName": "Sarah",
  "lastName": "Williams-Johnson",
  "department": "Marketing",
  "jobTitle": "Senior Marketing Director"
}
```

## 🗄️ Sample Data

The API comes pre-seeded with 3 users:

1. **John Doe** - Senior Software Engineer (Engineering)
2. **Jane Smith** - HR Manager (Human Resources)
3. **Michael Johnson** - System Administrator (IT)

## 🔍 User Model

```csharp
{
  "id": 1,
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@techhive.com",
  "phoneNumber": "+1-555-0100",
  "department": "Engineering",
  "jobTitle": "Senior Software Engineer",
  "hireDate": "2022-01-15",
  "isActive": true,
  "createdAt": "2024-01-01T00:00:00Z",
  "updatedAt": null
}
```

## ✅ Validation Rules

- **First Name**: Required, 2-50 characters
- **Last Name**: Required, 2-50 characters
- **Email**: Required, valid email format, must be unique
- **Phone Number**: Optional, valid phone format
- **Department**: Required, max 100 characters
- **Job Title**: Required, max 100 characters
- **Hire Date**: Required

## 🧪 Testing with cURL

```bash
# Get all users
curl -X GET https://localhost:5001/api/users

# Get user by ID
curl -X GET https://localhost:5001/api/users/1

# Create a new user
curl -X POST https://localhost:5001/api/users \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Alice",
    "lastName": "Brown",
    "email": "alice.brown@techhive.com",
    "department": "Finance",
    "jobTitle": "Financial Analyst",
    "hireDate": "2024-03-01"
  }'

# Update a user
curl -X PUT https://localhost:5001/api/users/1 \
  -H "Content-Type: application/json" \
  -d '{
    "jobTitle": "Lead Software Engineer"
  }'

# Deactivate a user
curl -X PATCH https://localhost:5001/api/users/1/deactivate

# Delete a user
curl -X DELETE https://localhost:5001/api/users/1
```

## 📁 Project Structure

```
UserManagementAPI/
├── Controllers/
│   └── UsersController.cs       # API endpoints
├── Data/
│   └── UserManagementDbContext.cs  # EF Core DbContext
├── DTOs/
│   ├── CreateUserDto.cs         # Create request DTO
│   ├── UpdateUserDto.cs         # Update request DTO
│   └── UserResponseDto.cs       # Response DTO
├── Models/
│   └── User.cs                  # User entity
├── Repositories/
│   ├── IUserRepository.cs       # Repository interface
│   └── UserRepository.cs        # Repository implementation
├── Program.cs                   # App configuration
└── UserManagementAPI.csproj     # Project file
```

## 🔒 CORS Configuration

CORS is configured to allow all origins, methods, and headers for development purposes. 
**Note:** In production, configure CORS with specific allowed origins.

## 📊 Response Codes

- `200 OK` - Success
- `201 Created` - Resource created successfully
- `204 No Content` - Delete successful
- `400 Bad Request` - Validation error
- `404 Not Found` - Resource not found
- `409 Conflict` - Duplicate email address

## 🎯 Next Steps

Consider adding these features:
- Authentication & Authorization
- Pagination for user lists
- Search and filtering capabilities
- Audit logging
- Database migration to SQL Server/PostgreSQL
- Unit and integration tests
- Docker containerization

## 📄 License

This project is part of TechHive Solutions internal tools.

---

**Built with ❤️ using .NET 10 and Microsoft Copilot**
