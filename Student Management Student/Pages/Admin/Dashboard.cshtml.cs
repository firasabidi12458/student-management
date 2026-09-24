using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementSystem.Models;
using Student_Management_Student.Services;

namespace Student_Management_Student.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class DashboardModel : PageModel
    {
        private readonly AdminUserService _adminUserService;
        private readonly AdminCourseService _courseService;
        private readonly ILogger<DashboardModel> _logger;

        public DashboardModel(
            AdminUserService adminUserService,
            AdminCourseService courseService,
            ILogger<DashboardModel> logger)
        {
            _adminUserService = adminUserService;
            _courseService = courseService;
            _logger = logger;
        }

        public int TotalUsers { get; set; }
        public int StudentCount { get; set; }
        public int TeacherCount { get; set; }
        public int CourseCount { get; set; }
        public List<AppUser> Users { get; set; } = new();
        public List<Course> Courses { get; set; } = new();
        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            try
            {
                TotalUsers = await _adminUserService.GetUserCountAsync();
                StudentCount = await _adminUserService.GetUserCountByRoleAsync("Student");
                TeacherCount = await _adminUserService.GetUserCountByRoleAsync("Teacher");
                CourseCount = await _courseService.GetCourseCountAsync();
                Users = await _adminUserService.GetAllUsersAsync(1, 5);
                var allCourses = await _courseService.GetAllCoursesAsync();
                Courses = allCourses.OrderByDescending(c => c.Id).Take(5).ToList();

                if (TempData["SuccessMessage"] != null)
                    SuccessMessage = TempData["SuccessMessage"]?.ToString();

                if (TempData["ErrorMessage"] != null)
                    ErrorMessage = TempData["ErrorMessage"]?.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading admin dashboard");
                ErrorMessage = "An error occurred while loading the dashboard.";
            }
        }
    }
}
