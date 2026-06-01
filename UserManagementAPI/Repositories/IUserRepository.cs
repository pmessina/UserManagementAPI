using UserManagementAPI.Models;

namespace UserManagementAPI.Repositories;

/// <summary>
/// Repository interface for user operations
/// </summary>
public interface IUserRepository
{
    Task<IEnumerable<User>> GetAllUsersAsync(bool includeInactive = false, int pageNumber = 1, int pageSize = 10);
    Task<int> GetUsersCountAsync(bool includeInactive = false);
    Task<User?> GetUserByIdAsync(int id);
    Task<User?> GetUserByEmailAsync(string email);
    Task<User> CreateUserAsync(User user);
    Task<User?> UpdateUserAsync(int id, User user);
    Task<bool> DeleteUserAsync(int id);
    Task<bool> UserExistsAsync(int id);
    Task<bool> EmailExistsAsync(string email, int? excludeUserId = null);
}
