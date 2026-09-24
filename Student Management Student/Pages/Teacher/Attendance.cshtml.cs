using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using StudentManagementSystem.Models;
using Student_Management_Student.Services;

namespace Student_Management_Student.Pages.Teacher
{
    [Authorize(Policy = "Permission:attendance.view")]
    public class AttendanceModel : PageModel
    {
        private readonly TeacherService _teacherService;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<AttendanceModel> _logger;

        public AttendanceModel(
            TeacherService teacherService,
            UserManager<AppUser> userManager,
            ILogger<AttendanceModel> logger)
        {
            _teacherService = teacherService;
            _userManager = userManager;
            _logger = logger;
        }

        public string TeacherName { get; set; } = string.Empty;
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
                AttendanceSummary = await _teacherService.GetAttendanceSummaryAsync(TeacherName);

                if (TempData["SuccessMessage"] != null)
                    SuccessMessage = TempData["SuccessMessage"]?.ToString();
                if (TempData["ErrorMessage"] != null)
                    ErrorMessage = TempData["ErrorMessage"]?.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading attendance for teacher");
                ErrorMessage = "An error occurred while loading attendance.";
            }
        }
    }
}
