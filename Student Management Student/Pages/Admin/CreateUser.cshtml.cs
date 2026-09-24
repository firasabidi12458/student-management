using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Student_Management_Student.Services;
using System.ComponentModel.DataAnnotations;

namespace Student_Management_Student.Pages.Admin
{
    /// <summary>
    /// Page model for creating new users by admin
    /// </summary>
    [Authorize(Policy = "Permission:users.manage")]
    public class CreateUserModel : PageModel
    {
        private readonly AdminUserService _adminUserService;
        private readonly ILogger<CreateUserModel> _logger;

        public CreateUserModel(AdminUserService adminUserService, ILogger<CreateUserModel> logger)
        {
            _adminUserService = adminUserService;
            _logger = logger;
        }

        [BindProperty]
        public CreateUserInputModel Input { get; set; } = new();

        public List<string> Errors { get; set; } = new();

        public class CreateUserInputModel
        {
            [Required(ErrorMessage = "First name is required.")]
            [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
            [Display(Name = "First Name")]
            public string FirstName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Last name is required.")]
            [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters.")]
            [Display(Name = "Last Name")]
            public string LastName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email is required.")]
            [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
            [Display(Name = "Email")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Date of birth is required.")]
            [Display(Name = "Date of Birth")]
            [DataType(DataType.Date)]
            public DateTime DateOfBirth { get; set; }

            [Required(ErrorMessage = "Password is required.")]
            [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long.")]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; } = string.Empty;

            [Required(ErrorMessage = "Please confirm your password.")]
            [DataType(DataType.Password)]
            [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
            [Display(Name = "Confirm Password")]
            public string ConfirmPassword { get; set; } = string.Empty;

            [Display(Name = "Assign Admin Role")]
            public bool AssignAdminRole { get; set; } = false;
        }

        public void OnGet()
        {
            // Load page
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                // Validate date of birth
                if (Input.DateOfBirth >= DateTime.Today)
                {
                    ModelState.AddModelError("Input.DateOfBirth", "Date of birth must be in the past.");
                    return Page();
                }

                // Create the user
                var (success, errors) = await _adminUserService.CreateUserAsync(
                    Input.FirstName,
                    Input.LastName,
                    Input.Email,
                    Input.DateOfBirth,
                    Input.Password
                );

                if (!success)
                {
                    Errors = errors;
                    return Page();
                }

                // Assign role if requested
                if (Input.AssignAdminRole)
                {
                    var createdUser = await _adminUserService.GetUserByEmailAsync(Input.Email);
                    if (createdUser != null)
                    {
                        var (roleSuccess, roleErrors) = await _adminUserService.AssignRoleAsync(
                            createdUser.Id,
                            "Admin"
                        );

                        if (!roleSuccess)
                        {
                            _logger.LogWarning($"Failed to assign Admin role to {Input.Email}: {string.Join(", ", roleErrors)}");
                        }
                    }
                }

                // Redirect to dashboard with success message
                TempData["SuccessMessage"] = $"User '{Input.FirstName} {Input.LastName}' created successfully!";
                return RedirectToPage("/Admin/Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating user: {ex.Message}");
                Errors.Add("An unexpected error occurred while creating the user.");
                return Page();
            }
        }
    }
}
