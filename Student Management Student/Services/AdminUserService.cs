using Microsoft.AspNetCore.Identity;
using StudentManagementSystem.Models;

namespace Student_Management_Student.Services
{
    /// <summary>
    /// Service for administrative user management operations
    /// </summary>
    public class AdminUserService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<AdminUserService> _logger;

        public AdminUserService(
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<AdminUserService> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }

        /// <summary>
        /// Get all users with pagination support
        /// </summary>
        public async Task<List<AppUser>> GetAllUsersAsync(int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var skip = (pageNumber - 1) * pageSize;
                var users = _userManager.Users
                    .Skip(skip)
                    .Take(pageSize)
                    .ToList();

                return await Task.FromResult(users);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving users: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Get total count of users
        /// </summary>
        public async Task<int> GetUserCountAsync()
        {
            try
            {
                return await Task.FromResult(_userManager.Users.Count());
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting user count: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Get a user by email
        /// </summary>
        public async Task<AppUser?> GetUserByEmailAsync(string email)
        {
            try
            {
                if (string.IsNullOrEmpty(email))
                    return null;

                return await _userManager.FindByEmailAsync(email);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving user by email {email}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Get a user by ID
        /// </summary>
        public async Task<AppUser?> GetUserByIdAsync(string userId)
        {
            try
            {
                if (string.IsNullOrEmpty(userId))
                    return null;

                return await _userManager.FindByIdAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving user {userId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Create a new user with password
        /// </summary>
        public async Task<(bool Success, List<string> Errors)> CreateUserAsync(
            string firstName,
            string lastName,
            string email,
            DateTime dateOfBirth,
            string password)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(firstName))
                    return (false, new List<string> { "First name is required." });

                if (string.IsNullOrWhiteSpace(lastName))
                    return (false, new List<string> { "Last name is required." });

                if (string.IsNullOrWhiteSpace(email))
                    return (false, new List<string> { "Email is required." });

                if (string.IsNullOrWhiteSpace(password))
                    return (false, new List<string> { "Password is required." });

                // Check if email already exists
                var existingUser = await _userManager.FindByEmailAsync(email);
                if (existingUser != null)
                    return (false, new List<string> { "An account with this email already exists." });

                // Create new user
                var newUser = new AppUser
                {
                    UserName = email,
                    Email = email,
                    FirstName = firstName,
                    LastName = lastName,
                    DateOfBirth = dateOfBirth,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    EmailConfirmed = true // Auto-confirm email for admin-created users
                };

                var result = await _userManager.CreateAsync(newUser, password);

                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    _logger.LogWarning($"Failed to create user {email}: {string.Join(", ", errors)}");
                    return (false, errors);
                }

                _logger.LogInformation($"User created successfully: {email}");
                return (true, new List<string>());
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating user: {ex.Message}");
                return (false, new List<string> { "An error occurred while creating the user." });
            }
        }

        /// <summary>
        /// Update user information
        /// </summary>
        public async Task<(bool Success, List<string> Errors)> UpdateUserAsync(
            string userId,
            string firstName,
            string lastName,
            DateTime dateOfBirth,
            bool isActive)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return (false, new List<string> { "User not found." });

                // Validate input
                if (string.IsNullOrWhiteSpace(firstName))
                    return (false, new List<string> { "First name is required." });

                if (string.IsNullOrWhiteSpace(lastName))
                    return (false, new List<string> { "Last name is required." });

                // Update user properties
                user.FirstName = firstName;
                user.LastName = lastName;
                user.DateOfBirth = dateOfBirth;
                user.IsActive = isActive;

                var result = await _userManager.UpdateAsync(user);

                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    _logger.LogWarning($"Failed to update user {userId}: {string.Join(", ", errors)}");
                    return (false, errors);
                }

                _logger.LogInformation($"User updated successfully: {userId}");
                return (true, new List<string>());
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating user: {ex.Message}");
                return (false, new List<string> { "An error occurred while updating the user." });
            }
        }

        /// <summary>
        /// Reset user password to a new password
        /// </summary>
        public async Task<(bool Success, List<string> Errors)> ResetUserPasswordAsync(
            string userId,
            string newPassword)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return (false, new List<string> { "User not found." });

                if (string.IsNullOrWhiteSpace(newPassword))
                    return (false, new List<string> { "Password is required." });

                // Generate password reset token
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                // Reset password using the token
                var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    _logger.LogWarning($"Failed to reset password for user {userId}: {string.Join(", ", errors)}");
                    return (false, errors);
                }

                _logger.LogInformation($"Password reset successfully for user: {userId}");
                return (true, new List<string>());
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error resetting password: {ex.Message}");
                return (false, new List<string> { "An error occurred while resetting the password." });
            }
        }

        /// <summary>
        /// Delete a user
        /// </summary>
        public async Task<(bool Success, List<string> Errors)> DeleteUserAsync(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return (false, new List<string> { "User not found." });

                var result = await _userManager.DeleteAsync(user);

                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    _logger.LogWarning($"Failed to delete user {userId}: {string.Join(", ", errors)}");
                    return (false, errors);
                }

                _logger.LogInformation($"User deleted successfully: {userId}");
                return (true, new List<string>());
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting user: {ex.Message}");
                return (false, new List<string> { "An error occurred while deleting the user." });
            }
        }

        /// <summary>
        /// Get user roles
        /// </summary>
        public async Task<List<string>> GetUserRolesAsync(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return new List<string>();

                var roles = await _userManager.GetRolesAsync(user);
                return roles.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting user roles: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Assign role to user
        /// </summary>
        public async Task<(bool Success, List<string> Errors)> AssignRoleAsync(string userId, string roleName)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return (false, new List<string> { "User not found." });

                var roleExists = await _roleManager.RoleExistsAsync(roleName);
                if (!roleExists)
                    return (false, new List<string> { "Role does not exist." });

                var result = await _userManager.AddToRoleAsync(user, roleName);

                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    return (false, errors);
                }

                _logger.LogInformation($"Role {roleName} assigned to user {userId}");
                return (true, new List<string>());
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error assigning role: {ex.Message}");
                return (false, new List<string> { "An error occurred while assigning the role." });
            }
        }

        /// <summary>
        /// Get count of users assigned to a specific role
        /// </summary>
        public async Task<int> GetUserCountByRoleAsync(string roleName)
        {
            try
            {
                var users = await _userManager.GetUsersInRoleAsync(roleName);
                return users.Count;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting user count for role {roleName}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Remove role from user
        /// </summary>
        public async Task<(bool Success, List<string> Errors)> RemoveRoleAsync(string userId, string roleName)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return (false, new List<string> { "User not found." });

                var result = await _userManager.RemoveFromRoleAsync(user, roleName);

                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    return (false, errors);
                }

                _logger.LogInformation($"Role {roleName} removed from user {userId}");
                return (true, new List<string>());
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error removing role: {ex.Message}");
                return (false, new List<string> { "An error occurred while removing the role." });
            }
        }
    }
}
