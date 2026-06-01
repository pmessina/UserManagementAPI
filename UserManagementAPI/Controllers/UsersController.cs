using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagementAPI.DTOs;
using UserManagementAPI.Models;
using UserManagementAPI.Repositories;

namespace UserManagementAPI.Controllers;

/// <summary>
/// API controller for user management operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserRepository userRepository, ILogger<UsersController> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    /// <summary>
    /// Get all users with pagination
    /// </summary>
    /// <param name="includeInactive">Include inactive users in the results</param>
    /// <param name="pageNumber">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 10, max: 100)</param>
    /// <returns>Paginated list of users</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<UserResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetAllUsers(
        [FromQuery] bool includeInactive = false,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            _logger.LogInformation("Retrieving all users. Include inactive: {IncludeInactive}, Page: {PageNumber}, Size: {PageSize}", 
                includeInactive, pageNumber, pageSize);

            // Validate pagination parameters
            if (pageNumber < 1)
            {
                return BadRequest(new { message = "Page number must be greater than 0" });
            }

            if (pageSize < 1 || pageSize > 100)
            {
                return BadRequest(new { message = "Page size must be between 1 and 100" });
            }

            var users = await _userRepository.GetAllUsersAsync(includeInactive, pageNumber, pageSize);
            var totalCount = await _userRepository.GetUsersCountAsync(includeInactive);
            var userDtos = users.Select(MapToResponseDto);

            Response.Headers.Append("X-Total-Count", totalCount.ToString());
            Response.Headers.Append("X-Page-Number", pageNumber.ToString());
            Response.Headers.Append("X-Page-Size", pageSize.ToString());

            return Ok(userDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving users");
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { message = "An error occurred while retrieving users" });
        }
    }

    /// <summary>
    /// Get a user by ID
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>User details</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserResponseDto>> GetUserById(int id)
    {
        try
        {
            _logger.LogInformation("Retrieving user with ID: {UserId}", id);

            if (id <= 0)
            {
                return BadRequest(new { message = "User ID must be greater than 0" });
            }

            var user = await _userRepository.GetUserByIdAsync(id);

            if (user == null)
            {
                _logger.LogWarning("User with ID {UserId} not found", id);
                return NotFound(new { message = $"User with ID {id} not found" });
            }

            return Ok(MapToResponseDto(user));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user with ID {UserId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { message = "An error occurred while retrieving the user" });
        }
    }

    /// <summary>
    /// Create a new user
    /// </summary>
    /// <param name="createUserDto">User creation data</param>
    /// <returns>Created user</returns>
    [HttpPost]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserResponseDto>> CreateUser([FromBody] CreateUserDto createUserDto)
    {
        try
        {
            // Normalize email
            var normalizedEmail = createUserDto.Email.Trim().ToLowerInvariant();
            _logger.LogInformation("Creating new user with email: {Email}", normalizedEmail);

            // Business logic validation
            if (createUserDto.HireDate > DateTime.UtcNow)
            {
                return BadRequest(new { message = "Hire date cannot be in the future" });
            }

            if (createUserDto.HireDate < new DateTime(1900, 1, 1))
            {
                return BadRequest(new { message = "Hire date is invalid" });
            }

            // Validate name doesn't contain only whitespace
            if (string.IsNullOrWhiteSpace(createUserDto.FirstName) || string.IsNullOrWhiteSpace(createUserDto.LastName))
            {
                return BadRequest(new { message = "First name and last name cannot be empty or whitespace" });
            }

            var user = new User
            {
                FirstName = createUserDto.FirstName.Trim(),
                LastName = createUserDto.LastName.Trim(),
                Email = normalizedEmail,
                PhoneNumber = createUserDto.PhoneNumber?.Trim(),
                Department = createUserDto.Department.Trim(),
                JobTitle = createUserDto.JobTitle.Trim(),
                HireDate = createUserDto.HireDate,
                IsActive = true
            };

            // Create user - repository handles duplicate email via database constraint
            var createdUser = await _userRepository.CreateUserAsync(user);
            _logger.LogInformation("User created successfully with ID: {UserId}", createdUser.Id);

            return CreatedAtAction(
                nameof(GetUserById),
                new { id = createdUser.Id },
                MapToResponseDto(createdUser)
            );
        }
        catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("duplicate", StringComparison.OrdinalIgnoreCase) == true ||
                                           ex.InnerException?.Message.Contains("unique", StringComparison.OrdinalIgnoreCase) == true)
        {
            _logger.LogWarning(ex, "Duplicate email detected: {Email}", createUserDto.Email);
            return Conflict(new { message = $"A user with email {createUserDto.Email} already exists" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user with email {Email}", createUserDto.Email);
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { message = "An error occurred while creating the user" });
        }
    }

    /// <summary>
    /// Update an existing user
    /// </summary>
    /// <param name="id">User ID</param>
    /// <param name="updateUserDto">User update data</param>
    /// <returns>Updated user</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserResponseDto>> UpdateUser(int id, [FromBody] UpdateUserDto updateUserDto)
    {
        try
        {
            _logger.LogInformation("Updating user with ID: {UserId}", id);

            if (id <= 0)
            {
                return BadRequest(new { message = "User ID must be greater than 0" });
            }

            var existingUser = await _userRepository.GetUserByIdAsync(id);
            if (existingUser == null)
            {
                _logger.LogWarning("User with ID {UserId} not found", id);
                return NotFound(new { message = $"User with ID {id} not found" });
            }

            // Business logic validation
            if (updateUserDto.HireDate.HasValue)
            {
                if (updateUserDto.HireDate.Value > DateTime.UtcNow)
                {
                    return BadRequest(new { message = "Hire date cannot be in the future" });
                }
                if (updateUserDto.HireDate.Value < new DateTime(1900, 1, 1))
                {
                    return BadRequest(new { message = "Hire date is invalid" });
                }
            }

            // Validate non-empty strings
            if (updateUserDto.FirstName != null && string.IsNullOrWhiteSpace(updateUserDto.FirstName))
            {
                return BadRequest(new { message = "First name cannot be empty or whitespace" });
            }
            if (updateUserDto.LastName != null && string.IsNullOrWhiteSpace(updateUserDto.LastName))
            {
                return BadRequest(new { message = "Last name cannot be empty or whitespace" });
            }
            if (updateUserDto.Department != null && string.IsNullOrWhiteSpace(updateUserDto.Department))
            {
                return BadRequest(new { message = "Department cannot be empty or whitespace" });
            }
            if (updateUserDto.JobTitle != null && string.IsNullOrWhiteSpace(updateUserDto.JobTitle))
            {
                return BadRequest(new { message = "Job title cannot be empty or whitespace" });
            }

            // Apply updates (only update fields that are provided)
            if (updateUserDto.FirstName != null) existingUser.FirstName = updateUserDto.FirstName.Trim();
            if (updateUserDto.LastName != null) existingUser.LastName = updateUserDto.LastName.Trim();
            if (updateUserDto.Email != null) existingUser.Email = updateUserDto.Email.Trim().ToLowerInvariant();
            if (updateUserDto.PhoneNumber != null) existingUser.PhoneNumber = updateUserDto.PhoneNumber.Trim();
            if (updateUserDto.Department != null) existingUser.Department = updateUserDto.Department.Trim();
            if (updateUserDto.JobTitle != null) existingUser.JobTitle = updateUserDto.JobTitle.Trim();
            if (updateUserDto.HireDate.HasValue) existingUser.HireDate = updateUserDto.HireDate.Value;
            if (updateUserDto.IsActive.HasValue) existingUser.IsActive = updateUserDto.IsActive.Value;

            var updatedUser = await _userRepository.UpdateUserAsync(id, existingUser);
            _logger.LogInformation("User with ID {UserId} updated successfully", id);

            return Ok(MapToResponseDto(updatedUser));
        }
        catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("duplicate", StringComparison.OrdinalIgnoreCase) == true ||
                                           ex.InnerException?.Message.Contains("unique", StringComparison.OrdinalIgnoreCase) == true)
        {
            _logger.LogWarning(ex, "Duplicate email detected during update for user ID {UserId}", id);
            return Conflict(new { message = "A user with this email already exists" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user with ID {UserId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { message = "An error occurred while updating the user" });
        }
    }

    /// <summary>
    /// Delete a user
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>No content</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteUser(int id)
    {
        try
        {
            _logger.LogInformation("Deleting user with ID: {UserId}", id);

            if (id <= 0)
            {
                return BadRequest(new { message = "User ID must be greater than 0" });
            }

            var deleted = await _userRepository.DeleteUserAsync(id);

            if (!deleted)
            {
                _logger.LogWarning("User with ID {UserId} not found", id);
                return NotFound(new { message = $"User with ID {id} not found" });
            }

            _logger.LogInformation("User with ID {UserId} deleted successfully", id);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user with ID {UserId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { message = "An error occurred while deleting the user" });
        }
    }

    /// <summary>
    /// Deactivate a user (soft delete)
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>Updated user</returns>
    [HttpPatch("{id}/deactivate")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserResponseDto>> DeactivateUser(int id)
    {
        try
        {
            _logger.LogInformation("Deactivating user with ID: {UserId}", id);

            if (id <= 0)
            {
                return BadRequest(new { message = "User ID must be greater than 0" });
            }

            var user = await _userRepository.GetUserByIdAsync(id);
            if (user == null)
            {
                _logger.LogWarning("User with ID {UserId} not found", id);
                return NotFound(new { message = $"User with ID {id} not found" });
            }

            user.IsActive = false;
            var updatedUser = await _userRepository.UpdateUserAsync(id, user);
            _logger.LogInformation("User with ID {UserId} deactivated successfully", id);

            return Ok(MapToResponseDto(updatedUser));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating user with ID {UserId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { message = "An error occurred while deactivating the user" });
        }
    }

    /// <summary>
    /// Activate a user
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>Updated user</returns>
    [HttpPatch("{id}/activate")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserResponseDto>> ActivateUser(int id)
    {
        try
        {
            _logger.LogInformation("Activating user with ID: {UserId}", id);

            if (id <= 0)
            {
                return BadRequest(new { message = "User ID must be greater than 0" });
            }

            var user = await _userRepository.GetUserByIdAsync(id);
            if (user == null)
            {
                _logger.LogWarning("User with ID {UserId} not found", id);
                return NotFound(new { message = $"User with ID {id} not found" });
            }

            user.IsActive = true;
            var updatedUser = await _userRepository.UpdateUserAsync(id, user);
            _logger.LogInformation("User with ID {UserId} activated successfully", id);

            return Ok(MapToResponseDto(updatedUser));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error activating user with ID {UserId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { message = "An error occurred while activating the user" });
        }
    }

    private static UserResponseDto MapToResponseDto(User user)
    {
        return new UserResponseDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Department = user.Department,
            JobTitle = user.JobTitle,
            HireDate = user.HireDate,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }
}
