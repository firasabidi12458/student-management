using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementSystem.Models;
using Student_Management_Student.Services;
using System.ComponentModel.DataAnnotations;

namespace Student_Management_Student.Pages.Admin
{
    /// <summary>
    /// Page model for editing existing users
    /// </summary>
    [Authorize(Policy = "Permission:users.manage")]
    public class EditUserModel : PageModel
    {
        private readonly AdminUserService _adminUserService;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<EditUserModel> _logger;

        public EditUserModel(
            AdminUserService adminUserService,
            UserManager<AppUser> userManager,
            ILogger<EditUserModel> logger)
        {
            _adminUserService = adminUserService;
            _userManager = userManager;
            _logger = logger;
        }

        [BindProperty]
        public EditUserInputModel Input { get; set; } = new();

        public AppUser? EditedUser { get; set; }
        public List<string> UserRoles { get; set; } = new();
        public List<string> Errors { get; set; } = new();

        public class EditUserInputModel
        {
            public string UserId { get; set; } = string.Empty;

            [Required(ErrorMessage = "First name is required.")]
            [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
            [Display(Name = "First Name")]
            public string FirstName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Last name is required.")]
            [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters.")]
            [Display(Name = "Last Name")]
            public string LastName { get; set; } = string.Empty;

            [Display(Name = "Email")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Date of birth is required.")]
            [Display(Name = "Date of Birth")]
            [DataType(DataType.Date)]
            public DateTime DateOfBirth { get; set; }

            [Display(Name = "Active")]
            public bool IsActive { get; set; }

            [Display(Name = "New Password")]
            [DataType(DataType.Password)]
            [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long.")]
            public string? NewPassword { get; set; }

            [Display(Name = "Confirm New Password")]
            [DataType(DataType.Password)]
            [Compare("NewPassword", ErrorMessage = "The password and confirmation password do not match.")]
            public string? ConfirmNewPassword { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return RedirectToPage("/Admin/Dashboard");
            }

            try
            {
                EditedUser = await _adminUserService.GetUserByIdAsync(id);
                if (EditedUser == null)
                {
                    return RedirectToPage("/Admin/Dashboard");
                }

                // Load user roles
                UserRoles = await _adminUserService.GetUserRolesAsync(id);

                // Populate input model
                Input = new EditUserInputModel
                {
                    UserId = EditedUser.Id,
                    FirstName = EditedUser.FirstName,
                    LastName = EditedUser.LastName,
                    Email = EditedUser.Email ?? string.Empty,
                    DateOfBirth = EditedUser.DateOfBirth,
                    IsActive = EditedUser.IsActive
                };

                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading user: {ex.Message}");
                return RedirectToPage("/Admin/Dashboard");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Reload user data
                EditedUser = await _adminUserService.GetUserByIdAsync(Input.UserId);
                UserRoles = await _adminUserService.GetUserRolesAsync(Input.UserId);
                return Page();
            }

            try
            {
                // Validate date of birth
                if (Input.DateOfBirth >= DateTime.Today)
                {
                    ModelState.AddModelError("Input.DateOfBirth", "Date of birth must be in the past.");
                    EditedUser = await _adminUserService.GetUserByIdAsync(Input.UserId);
                    UserRoles = await _adminUserService.GetUserRolesAsync(Input.UserId);
                    return Page();
                }

                // Update user information
                var (success, errors) = await _adminUserService.UpdateUserAsync(
                    Input.UserId,
                    Input.FirstName,
                    Input.LastName,
                    Input.DateOfBirth,
                    Input.IsActive
                );

                if (!success)
                {
                    Errors = errors;
                    EditedUser = await _adminUserService.GetUserByIdAsync(Input.UserId);
                    UserRoles = await _adminUserService.GetUserRolesAsync(Input.UserId);
                    return Page();
                }

                // Reset password if new password provided
                if (!string.IsNullOrWhiteSpace(Input.NewPassword))
                {
                    var (pwdSuccess, pwdErrors) = await _adminUserService.ResetUserPasswordAsync(
                        Input.UserId,
                        Input.NewPassword
                    );

                    if (!pwdSuccess)
                    {
                        Errors.Add("User updated but password reset failed: " + string.Join(", ", pwdErrors));
                    }
                }

                // Redirect with success message
                TempData["SuccessMessage"] = $"User '{Input.FirstName} {Input.LastName}' updated successfully!";
                return RedirectToPage("/Admin/Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating user: {ex.Message}");
                Errors.Add("An unexpected error occurred while updating the user.");
                EditedUser = await _adminUserService.GetUserByIdAsync(Input.UserId);
                UserRoles = await _adminUserService.GetUserRolesAsync(Input.UserId);
                return Page();
            }
        }
    }
}
