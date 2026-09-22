using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace Student_Management_Student.Pages
{
    public class IndexModel : PageModel
    {
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(
            SignInManager<AppUser> signInManager,
            UserManager<AppUser> userManager,
            ILogger<IndexModel> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
        }

        // ── Which tab is active ──
        public string ActiveTab { get; set; } = "login";

        // ── Validation feedback ──
        public List<string> ErrorMessages { get; set; } = new();
        public string? SuccessMessage { get; set; }

        // ── Login fields (kept across postback) ──
        public string? LoginEmail { get; set; }

        // ── Register fields (kept across postback) ──
        public string? RegFirstName { get; set; }
        public string? RegLastName { get; set; }
        public string? RegEmail { get; set; }
        public DateTime? RegDateOfBirth { get; set; }

        // ────────────────────────────────────────
        //  GET – redirect authenticated users
        // ────────────────────────────────────────
        public async Task<IActionResult> OnGetAsync()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return await RedirectByRoleAsync();
            }
            return Page();
        }

        // ────────────────────────────────────────
        //  POST – Login handler
        // ────────────────────────────────────────
        public async Task<IActionResult> OnPostLoginAsync(
            string loginEmail,
            string loginPassword,
            bool rememberMe = false)
        {
            ActiveTab = "login";
            LoginEmail = loginEmail;

            if (string.IsNullOrWhiteSpace(loginEmail) || string.IsNullOrWhiteSpace(loginPassword))
            {
                ErrorMessages.Add("Email and password are required.");
                return Page();
            }

            var result = await _signInManager.PasswordSignInAsync(
                loginEmail,
                loginPassword,
                rememberMe,
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                _logger.LogInformation("User {Email} logged in.", loginEmail);
                return await RedirectByRoleAsync(loginEmail);
            }

            if (result.IsLockedOut)
            {
                ErrorMessages.Add("Your account has been locked out due to multiple failed attempts. Please try again in 5 minutes.");
                return Page();
            }

            ErrorMessages.Add("Invalid email or password. Please try again.");
            return Page();
        }

        // ────────────────────────────────────────
        //  POST – Register handler
        // ────────────────────────────────────────
        public async Task<IActionResult> OnPostRegisterAsync(
            string regFirstName,
            string regLastName,
            string regEmail,
            DateTime regDateOfBirth,
            string regPassword,
            string regConfirmPassword)
        {
            ActiveTab = "register";
            RegFirstName = regFirstName;
            RegLastName = regLastName;
            RegEmail = regEmail;
            RegDateOfBirth = regDateOfBirth;

            // Basic validation
            if (string.IsNullOrWhiteSpace(regFirstName) ||
                string.IsNullOrWhiteSpace(regLastName) ||
                string.IsNullOrWhiteSpace(regEmail) ||
                string.IsNullOrWhiteSpace(regPassword))
            {
                ErrorMessages.Add("All fields are required.");
                return Page();
            }

            if (regPassword != regConfirmPassword)
            {
                ErrorMessages.Add("Passwords do not match.");
                return Page();
            }

            if (regPassword.Length < 6)
            {
                ErrorMessages.Add("Password must be at least 6 characters.");
                return Page();
            }

            var user = new AppUser
            {
                FirstName = regFirstName,
                LastName = regLastName,
                UserName = regEmail,
                Email = regEmail,
                DateOfBirth = regDateOfBirth,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, regPassword);

            if (result.Succeeded)
            {
                _logger.LogInformation("New user {Email} registered.", regEmail);

                // Assign the Student role by default
                await _userManager.AddToRoleAsync(user, "Student");

                // Auto sign-in after registration
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToPage("/Dashboard");
            }

            foreach (var error in result.Errors)
            {
                ErrorMessages.Add(error.Description);
            }

            return Page();
        }

        // ────────────────────────────────────────
        //  Helper – role-based redirect
        // ────────────────────────────────────────
        private Task<IActionResult> RedirectByRoleAsync(string? email = null)
        {
            // All roles go to the unified dashboard
            return Task.FromResult<IActionResult>(RedirectToPage("/Dashboard"));
        }
    }
}
