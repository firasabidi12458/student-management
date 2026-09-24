using CRUDWithRazorPages.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;
using Student_Management_Student.Services;

namespace Student_Management_Student.Pages.Teacher
{
    [Authorize(Policy = "Permission:users.view")]
    public class StudentsModel : PageModel
    {
        private readonly TeacherService _teacherService;
        private readonly UserManager<AppUser> _userManager;
        private readonly App_database _db;
        private readonly ILogger<StudentsModel> _logger;

        public StudentsModel(
            TeacherService teacherService,
            UserManager<AppUser> userManager,
            App_database db,
            ILogger<StudentsModel> logger)
        {
            _teacherService = teacherService;
            _userManager = userManager;
            _db = db;
            _logger = logger;
        }

        public string TeacherName { get; set; } = string.Empty;
        public List<StudentInfo> Students { get; set; } = new();
        public string? ErrorMessage { get; set; }

        public class StudentInfo
        {
            public string FullName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string CourseName { get; set; } = string.Empty;
            public DateTime EnrollmentDate { get; set; }
        }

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
                var teacherCourses = await _db.Courses
                    .Where(c => c.Instructor == TeacherName)
                    .Select(c => c.Id)
                    .ToListAsync();

                var enrollments = await _db.StudentCourses
                    .Include(sc => sc.Student)
                    .Include(sc => sc.Course)
                    .Where(sc => teacherCourses.Contains(sc.CourseId))
                    .OrderBy(sc => sc.Student!.LastName)
                    .ToListAsync();

                Students = enrollments.Select(sc => new StudentInfo
                {
                    FullName = sc.Student?.FullName ?? "Unknown",
                    Email = sc.Student?.Email ?? "",
                    CourseName = sc.Course?.Name ?? "Unknown",
                    EnrollmentDate = sc.EnrollmentDate
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading students for teacher");
                ErrorMessage = "An error occurred while loading students.";
            }
        }
    }
}
