using CRUDWithRazorPages.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;
using Student_Management_Student.Services;

namespace Student_Management_Student.Pages
{
    [Authorize]
    public class DashboardModel : PageModel
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly App_database _db;
        private readonly AdminUserService _adminUserService;
        private readonly AdminCourseService _courseService;
        private readonly ILogger<DashboardModel> _logger;

        public DashboardModel(
            UserManager<AppUser> userManager,
            App_database db,
            AdminUserService adminUserService,
            AdminCourseService courseService,
            ILogger<DashboardModel> logger)
        {
            _userManager = userManager;
            _db = db;
            _adminUserService = adminUserService;
            _courseService = courseService;
            _logger = logger;
        }

        // ── Current user info ──
        public AppUser? CurrentUser { get; set; }
        public string UserRole { get; set; } = "Student";
        public bool IsAdmin { get; set; }
        public bool IsTeacher { get; set; }
        public bool IsStudent { get; set; }
        public string Initials { get; set; } = string.Empty;

        // ── Admin stats ──
        public int TotalUsers { get; set; }
        public int StudentCount { get; set; }
        public int TeacherCount { get; set; }
        public int CourseCount { get; set; }
        public List<AppUser> RecentUsers { get; set; } = new();

        // ── Student stats ──
        public int CoursesEnrolled { get; set; }
        public double Gpa { get; set; }
        public double AttendanceRate { get; set; }
        public int TotalCredits { get; set; }

        // ── Messages ──
        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                CurrentUser = await _userManager.GetUserAsync(User);
                if (CurrentUser == null)
                    return RedirectToPage("/Index");

                Initials = ((CurrentUser.FirstName?.Length > 0 ? CurrentUser.FirstName[0].ToString() : "") +
                            (CurrentUser.LastName?.Length > 0 ? CurrentUser.LastName[0].ToString() : "")).ToUpper();

                var roles = await _userManager.GetRolesAsync(CurrentUser);
                IsAdmin = roles.Contains("Admin");
                IsTeacher = roles.Contains("Teacher");
                IsStudent = roles.Contains("Student");
                UserRole = IsAdmin ? "Admin" : IsTeacher ? "Teacher" : "Student";

                // Load admin stats if admin
                if (UserRole == "Admin")
                {
                    TotalUsers = await _adminUserService.GetUserCountAsync();
                    StudentCount = await _adminUserService.GetUserCountByRoleAsync("Student");
                    TeacherCount = await _adminUserService.GetUserCountByRoleAsync("Teacher");
                    CourseCount = await _courseService.GetCourseCountAsync();
                    RecentUsers = await _adminUserService.GetAllUsersAsync(1, 5);
                }

                // Load student stats for students (and admins for overview)
                if (UserRole == "Student" || UserRole == "Admin")
                {
                    var enrollments = await _db.StudentCourses
                        .Include(sc => sc.Course)
                        .Where(sc => sc.StudentId == CurrentUser.Id)
                        .ToListAsync();

                    CoursesEnrolled = enrollments.Count;
                    TotalCredits = enrollments.Sum(e => e.Course?.Credits ?? 0);

                    var gradePoints = enrollments
                        .Where(e => e.GradePoints.HasValue)
                        .Select(e => e.GradePoints!.Value)
                        .ToList();
                    Gpa = gradePoints.Any() ? gradePoints.Average() : 0.0;

                    var attendance = await _db.Attendances
                        .Where(a => a.StudentId == CurrentUser.Id)
                        .ToListAsync();
                    var total = attendance.Count;
                    var present = attendance.Count(a => a.Status == "Present" || a.Status == "Late");
                    AttendanceRate = total > 0 ? present * 100.0 / total : 0;
                }

                // Also load course count for all roles
                if (UserRole != "Admin")
                {
                    CourseCount = await _courseService.GetCourseCountAsync();
                }

                if (TempData["SuccessMessage"] != null)
                    SuccessMessage = TempData["SuccessMessage"]?.ToString();
                if (TempData["ErrorMessage"] != null)
                    ErrorMessage = TempData["ErrorMessage"]?.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dashboard");
                ErrorMessage = "An error occurred while loading the dashboard.";
            }

            return Page();
        }
    }
}
