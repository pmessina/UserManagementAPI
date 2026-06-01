using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using UserManagementAPI.Data;
using UserManagementAPI.Middleware;
using UserManagementAPI.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Configure Entity Framework with In-Memory Database
builder.Services.AddDbContext<UserManagementDbContext>(options =>
    options.UseInMemoryDatabase("UserManagementDb"));

// Register repository
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Add OpenAPI documentation (native .NET support)
builder.Services.AddOpenApi();

// Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("DefaultPolicy", policy =>
    {
        if (builder.Environment.IsDevelopment())
        {
            // Allow all in development
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        }
        else
        {
            // Restrict in production - update with your actual allowed origins
            policy.WithOrigins("https://yourdomain.com")
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials();
        }
    });
});

var app = builder.Build();

// Seed the database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<UserManagementDbContext>();
    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline

// MIDDLEWARE ORDER IS CRITICAL:
// 1. Exception Handling - catches all unhandled exceptions
// 2. Authentication - validates tokens before processing requests
// 3. Logging - logs all requests and responses

// 1. Exception handling middleware (FIRST - catches all exceptions)
app.UseExceptionHandling();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseCors("DefaultPolicy");

// 2. Authentication middleware (SECOND - validates tokens)
app.UseTokenAuthentication();

app.UseAuthorization();

// 3. Request logging middleware (LAST - logs after auth)
app.UseRequestLogging();

app.MapControllers();

app.Run();
