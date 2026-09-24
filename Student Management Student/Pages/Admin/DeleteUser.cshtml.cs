using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementSystem.Models;
using Student_Management_Student.Services;

namespace Student_Management_Student.Pages.Admin
{
    /// <summary>
    /// Page model for deleting users with confirmation
    /// </summary>
    [Authorize(Policy = "Permission:users.manage")]
    public class DeleteUserModel : PageModel
    {
        private readonly AdminUserService _adminUserService;
        private readonly ILogger<DeleteUserModel> _logger;

        public DeleteUserModel(AdminUserService adminUserService, ILogger<DeleteUserModel> logger)
        {
            _adminUserService = adminUserService;
            _logger = logger;
        }

        public AppUser? UserToDelete { get; set; }
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return RedirectToPage("/Admin/Dashboard");
            }

            try
            {
                UserToDelete = await _adminUserService.GetUserByIdAsync(id);
                if (UserToDelete == null)
                {
                    return RedirectToPage("/Admin/Dashboard");
                }

                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading user: {ex.Message}");
                return RedirectToPage("/Admin/Dashboard");
            }
        }

        public async Task<IActionResult> OnPostAsync(string? id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return RedirectToPage("/Admin/Dashboard");
            }

            try
            {
                // Get user before deletion for logging
                var user = await _adminUserService.GetUserByIdAsync(id);
                if (user == null)
                {
                    return RedirectToPage("/Admin/Dashboard");
                }

                // Delete the user
                var (success, errors) = await _adminUserService.DeleteUserAsync(id);

                if (!success)
                {
                    ErrorMessage = string.Join(", ", errors);
                    UserToDelete = user;
                    return Page();
                }

                _logger.LogInformation($"User deleted: {user.Email} ({user.FullName})");

                // Redirect with success message
                TempData["SuccessMessage"] = $"User '{user.FullName}' has been deleted successfully!";
                return RedirectToPage("/Admin/Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting user: {ex.Message}");
                ErrorMessage = "An unexpected error occurred while deleting the user.";

                // Try to reload user for display
                if (!string.IsNullOrEmpty(id))
                {
                    UserToDelete = await _adminUserService.GetUserByIdAsync(id);
                }

                return Page();
            }
        }
    }
}
