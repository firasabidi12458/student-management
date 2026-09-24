using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using StudentManagementSystem.Models;
using Student_Management_Student.Services;

namespace Student_Management_Student.Pages.Teacher
{
    [Authorize(Policy = "Permission:grades.view")]
    public class GradesModel : PageModel
    {
        private readonly TeacherService _teacherService;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<GradesModel> _logger;

        public GradesModel(
            TeacherService teacherService,
            UserManager<AppUser> userManager,
            ILogger<GradesModel> logger)
        {
            _teacherService = teacherService;
            _userManager = userManager;
            _logger = logger;
        }

        public string TeacherName { get; set; } = string.Empty;
        public List<Grade> Grades { get; set; } = new();
        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            try
            {
                var currentUser = await _userManager.GetUserAsync(User);
                if (currentUser == null)
                {
                    ErrorMessage = "Unable to load user information.";
                    return;
                }

                TeacherName = currentUser.FullName;
                Grades = await _teacherService.GetRecentGradesAsync(TeacherName, 50);

                if (TempData["SuccessMessage"] != null)
                    SuccessMessage = TempData["SuccessMessage"]?.ToString();
                if (TempData["ErrorMessage"] != null)
                    ErrorMessage = TempData["ErrorMessage"]?.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading grades for teacher");
                ErrorMessage = "An error occurred while loading grades.";
            }
        }
    }
}
