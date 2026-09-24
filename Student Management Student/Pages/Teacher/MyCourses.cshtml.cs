using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using StudentManagementSystem.Models;
using Student_Management_Student.Services;

namespace Student_Management_Student.Pages.Teacher
{
    [Authorize(Policy = "Permission:courses.view")]
    public class MyCoursesModel : PageModel
    {
        private readonly TeacherService _teacherService;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<MyCoursesModel> _logger;

        public MyCoursesModel(
            TeacherService teacherService,
            UserManager<AppUser> userManager,
            ILogger<MyCoursesModel> logger)
        {
            _teacherService = teacherService;
            _userManager = userManager;
            _logger = logger;
        }

        public string TeacherName { get; set; } = string.Empty;
        public List<Course> Courses { get; set; } = new();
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
                Courses = await _teacherService.GetTeacherCoursesAsync(TeacherName);

                if (TempData["SuccessMessage"] != null)
                    SuccessMessage = TempData["SuccessMessage"]?.ToString();
                if (TempData["ErrorMessage"] != null)
                    ErrorMessage = TempData["ErrorMessage"]?.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading teacher courses");
                ErrorMessage = "An error occurred while loading courses.";
            }
        }
    }
}
