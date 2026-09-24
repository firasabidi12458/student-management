using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementSystem.Models;
using Student_Management_Student.Services;

namespace Student_Management_Student.Pages.Admin
{
    [Authorize(Policy = "Permission:courses.manage")]
    public class DeleteCourseModel : PageModel
    {
        private readonly AdminCourseService _courseService;

        public DeleteCourseModel(AdminCourseService courseService)
        {
            _courseService = courseService;
        }

        public List<Course> Courses { get; set; } = new();
        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            Courses = await _courseService.GetAllCoursesAsync();

            if (TempData["SuccessMessage"] != null)
                SuccessMessage = TempData["SuccessMessage"]?.ToString();

            if (TempData["ErrorMessage"] != null)
                ErrorMessage = TempData["ErrorMessage"]?.ToString();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var (success, errors) = await _courseService.DeleteCourseAsync(id);

            if (success)
            {
                TempData["SuccessMessage"] = "Course deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = errors.FirstOrDefault() ?? "Failed to delete course.";
            }

            return RedirectToPage();
        }
    }
}
