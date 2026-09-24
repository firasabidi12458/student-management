using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using StudentManagementSystem.Models;
using Student_Management_Student.Services;

namespace Student_Management_Student.Pages.Teacher
{
    [Authorize(Policy = "Permission:stats.view")]
    public class DashboardModel : PageModel
    {
        private readonly TeacherService _teacherService;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<DashboardModel> _logger;

        public DashboardModel(
            TeacherService teacherService,
            UserManager<AppUser> userManager,
            ILogger<DashboardModel> logger)
        {
            _teacherService = teacherService;
            _userManager = userManager;
            _logger = logger;
        }

        public string TeacherName { get; set; } = string.Empty;
        public int CourseCount { get; set; }
        public int TotalStudents { get; set; }
        public int ScheduleCount { get; set; }
        public List<Course> Courses { get; set; } = new();
        public List<ClassSchedule> Schedules { get; set; } = new();
        public List<ClassSchedule> TodayClasses { get; set; } = new();
        public List<Grade> RecentGrades { get; set; } = new();
        public Dictionary<string, int> AttendanceSummary { get; set; } = new();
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

                // Load dashboard data
                CourseCount = (await _teacherService.GetTeacherCoursesAsync(TeacherName)).Count;
                TotalStudents = await _teacherService.GetTotalStudentsAsync(TeacherName);
                ScheduleCount = (await _teacherService.GetUpcomingSchedulesAsync(TeacherName)).Count;

                Courses = await _teacherService.GetTeacherCoursesAsync(TeacherName);
                Schedules = await _teacherService.GetUpcomingSchedulesAsync(TeacherName);
                TodayClasses = await _teacherService.GetTodayClassesAsync(TeacherName);
                RecentGrades = await _teacherService.GetRecentGradesAsync(TeacherName, 5);
                AttendanceSummary = await _teacherService.GetAttendanceSummaryAsync(TeacherName);

                if (TempData["SuccessMessage"] != null)
                    SuccessMessage = TempData["SuccessMessage"]?.ToString();

                if (TempData["ErrorMessage"] != null)
                    ErrorMessage = TempData["ErrorMessage"]?.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading teacher dashboard");
                ErrorMessage = "An error occurred while loading the dashboard.";
            }
        }
    }
}
