using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using StudentManagementSystem.Models;
using Student_Management_Student.Services;

namespace Student_Management_Student.Pages.Teacher
{
    [Authorize(Policy = "Permission:courses.view")]
    public class ScheduleModel : PageModel
    {
        private readonly TeacherService _teacherService;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<ScheduleModel> _logger;

        public ScheduleModel(
            TeacherService teacherService,
            UserManager<AppUser> userManager,
            ILogger<ScheduleModel> logger)
        {
            _teacherService = teacherService;
            _userManager = userManager;
            _logger = logger;
        }

        public string TeacherName { get; set; } = string.Empty;
        public List<ClassSchedule> Schedules { get; set; } = new();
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
                Schedules = await _teacherService.GetUpcomingSchedulesAsync(TeacherName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading schedule for teacher");
                ErrorMessage = "An error occurred while loading schedule.";
            }
        }
    }
}
