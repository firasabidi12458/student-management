using CRUDWithRazorPages.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;

namespace Student_Management_Student.Pages.Student
{
    [Authorize(Policy = "Permission:courses.view")]
    public class CoursesModel : PageModel
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly App_database _db;

        public CoursesModel(UserManager<AppUser> userManager, App_database db)
        {
            _userManager = userManager;
            _db = db;
        }

        public List<StudentCourse> Enrollments { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToPage("/Account/Login");

            Enrollments = await _db.StudentCourses
                .Include(sc => sc.Course)
                .Where(sc => sc.StudentId == user.Id)
                .OrderBy(sc => sc.Course!.Name)
                .ToListAsync();

            // Seed sample data if empty (for demonstration)
            if (!Enrollments.Any() && !await _db.Courses.AnyAsync())
            {
                await SeedSampleDataAsync(user.Id);
                Enrollments = await _db.StudentCourses
                    .Include(sc => sc.Course)
                    .Where(sc => sc.StudentId == user.Id)
                    .OrderBy(sc => sc.Course!.Name)
                    .ToListAsync();
            }

            return Page();
        }

        private async Task SeedSampleDataAsync(string userId)
        {
            var courses = new List<Course>
            {
                new() { Code = "CS101", Name = "Introduction to Computer Science", Credits = 3, Instructor = "Dr. Smith", Schedule = "Mon/Wed 9:00–10:30", Room = "Lab A-101", Status = "Active" },
                new() { Code = "MATH201", Name = "Calculus II",                    Credits = 4, Instructor = "Prof. Johnson", Schedule = "Tue/Thu 11:00–12:30", Room = "Room B-205", Status = "Active" },
                new() { Code = "ENG101", Name = "Technical Writing",               Credits = 2, Instructor = "Dr. Williams", Schedule = "Fri 14:00–16:00", Room = "Room C-310", Status = "Active" },
                new() { Code = "PHYS101", Name = "Physics I",                      Credits = 4, Instructor = "Prof. Brown", Schedule = "Mon/Wed/Fri 8:00–9:00", Room = "Lab D-120", Status = "Active" },
            };
            _db.Courses.AddRange(courses);
            await _db.SaveChangesAsync();

            var enrollments = courses.Select(c => new StudentCourse
            {
                StudentId = userId,
                CourseId = c.Id,
                EnrollmentDate = DateTime.UtcNow,
                Grade = c.Code == "CS101" ? "A" : c.Code == "MATH201" ? "B+" : "",
                GradePoints = c.Code == "CS101" ? 4.0 : c.Code == "MATH201" ? 3.3 : null
            }).ToList();
            _db.StudentCourses.AddRange(enrollments);
            await _db.SaveChangesAsync();
        }
    }
}
