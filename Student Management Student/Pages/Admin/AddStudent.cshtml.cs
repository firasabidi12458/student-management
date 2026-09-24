using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Student_Management_Student.Services;
using System.ComponentModel.DataAnnotations;

namespace Student_Management_Student.Pages.Admin
{
    [Authorize(Policy = "Permission:users.manage")]
    public class AddStudentModel : PageModel
    {
        private readonly AdminUserService _adminUserService;
        private readonly ILogger<AddStudentModel> _logger;

        public AddStudentModel(AdminUserService adminUserService, ILogger<AddStudentModel> logger)
        {
            _adminUserService = adminUserService;
            _logger = logger;
        }

        [BindProperty]
        public StudentInputModel Input { get; set; } = new();

        public List<string> Errors { get; set; } = new();

        public class StudentInputModel
        {
            [Required(ErrorMessage = "First name is required.")]
            [StringLength(50)]
            [Display(Name = "First Name")]
            public string FirstName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Last name is required.")]
            [StringLength(50)]
            [Display(Name = "Last Name")]
            public string LastName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email is required.")]
            [EmailAddress]
            [Display(Name = "Email")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Date of birth is required.")]
            [DataType(DataType.Date)]
            [Display(Name = "Date of Birth")]
            public DateTime DateOfBirth { get; set; }

            [Required(ErrorMessage = "Password is required.")]
            [StringLength(100, MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; } = string.Empty;

            [Required]
            [DataType(DataType.Password)]
            [Compare("Password", ErrorMessage = "Passwords do not match.")]
            [Display(Name = "Confirm Password")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            if (Input.DateOfBirth >= DateTime.Today)
            {
                ModelState.AddModelError("Input.DateOfBirth", "Date of birth must be in the past.");
                return Page();
            }

            var (success, errors) = await _adminUserService.CreateUserAsync(
                Input.FirstName, Input.LastName, Input.Email, Input.DateOfBirth, Input.Password);

            if (!success)
            {
                Errors = errors;
                return Page();
            }

            var user = await _adminUserService.GetUserByEmailAsync(Input.Email);
            if (user != null)
            {
                await _adminUserService.AssignRoleAsync(user.Id, "Student");
            }

            TempData["SuccessMessage"] = $"Student '{Input.FirstName} {Input.LastName}' added successfully!";
            return RedirectToPage("/Admin/Dashboard");
        }
    }
}
