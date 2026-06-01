using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Models;

namespace UserManagementAPI.Data;

/// <summary>
/// Database context for User Management API
/// </summary>
public class UserManagementDbContext : DbContext
{
    public UserManagementDbContext(DbContextOptions<UserManagementDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.IsActive);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Department).IsRequired().HasMaxLength(100);
            entity.Property(e => e.JobTitle).IsRequired().HasMaxLength(100);
        });

        // Seed initial data
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@techhive.com",
                PhoneNumber = "+1-555-0100",
                Department = "Engineering",
                JobTitle = "Senior Software Engineer",
                HireDate = new DateTime(2022, 1, 15),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Id = 2,
                FirstName = "Jane",
                LastName = "Smith",
                Email = "jane.smith@techhive.com",
                PhoneNumber = "+1-555-0101",
                Department = "Human Resources",
                JobTitle = "HR Manager",
                HireDate = new DateTime(2021, 6, 10),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Id = 3,
                FirstName = "Michael",
                LastName = "Johnson",
                Email = "michael.johnson@techhive.com",
                PhoneNumber = "+1-555-0102",
                Department = "IT",
                JobTitle = "System Administrator",
                HireDate = new DateTime(2023, 3, 20),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        );
    }
}
