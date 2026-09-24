using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Student_Management_Student.Services;

namespace Student_Management_Student.Pages.Admin
{
    [Authorize(Policy = "Permission:stats.view")]
    public class ViewStatsModel : PageModel
    {
        private readonly AdminUserService _adminUserService;
        private readonly AdminCourseService _courseService;

        public ViewStatsModel(AdminUserService adminUserService, AdminCourseService courseService)
        {
            _adminUserService = adminUserService;
            _courseService = courseService;
        }

        public int TotalUsers { get; set; }
        public int StudentCount { get; set; }
        public int TeacherCount { get; set; }
        public int AdminCount { get; set; }
        public int CourseCount { get; set; }
        public int ActiveCourses { get; set; }
        public int TotalEnrollments { get; set; }

        public async Task OnGetAsync()
        {
            TotalUsers = await _adminUserService.GetUserCountAsync();
            StudentCount = await _adminUserService.GetUserCountByRoleAsync("Student");
            TeacherCount = await _adminUserService.GetUserCountByRoleAsync("Teacher");
            AdminCount = await _adminUserService.GetUserCountByRoleAsync("Admin");
            CourseCount = await _courseService.GetCourseCountAsync();

            var courses = await _courseService.GetAllCoursesAsync();
            ActiveCourses = courses.Count(c => c.Status == "Active");
            TotalEnrollments = courses.Sum(c => c.EnrolledCount);
        }
    }
}
