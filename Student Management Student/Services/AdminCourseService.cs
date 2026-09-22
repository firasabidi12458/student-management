using CRUDWithRazorPages.DAL;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;

namespace Student_Management_Student.Services
{
    public class AdminCourseService
    {
        private readonly App_database _context;
        private readonly ILogger<AdminCourseService> _logger;

        public AdminCourseService(App_database context, ILogger<AdminCourseService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Course>> GetAllCoursesAsync()
        {
            return await _context.Courses
                .OrderBy(c => c.Code)
                .ToListAsync();
        }

        public async Task<int> GetCourseCountAsync()
        {
            return await _context.Courses.CountAsync();
        }

        public async Task<Course?> GetCourseByIdAsync(int id)
        {
            return await _context.Courses.FindAsync(id);
        }

        public async Task<(bool Success, List<string> Errors)> CreateCourseAsync(
            string code,
            string name,
            string description,
            int credits,
            string instructor,
            string schedule,
            string room,
            int capacity)
        {
            try
            {
                var errors = new List<string>();

                if (string.IsNullOrWhiteSpace(code))
                    errors.Add("Course code is required.");
                if (string.IsNullOrWhiteSpace(name))
                    errors.Add("Course name is required.");
                if (credits <= 0)
                    errors.Add("Credits must be greater than zero.");
                if (capacity <= 0)
                    errors.Add("Capacity must be greater than zero.");

                if (errors.Count > 0)
                    return (false, errors);

                var normalizedCode = code.Trim().ToUpperInvariant();
                var codeExists = await _context.Courses.AnyAsync(c => c.Code == normalizedCode);
                if (codeExists)
                    return (false, new List<string> { "A course with this code already exists." });

                var course = new Course
                {
                    Code = normalizedCode,
                    Name = name.Trim(),
                    Description = description?.Trim() ?? string.Empty,
                    Credits = credits,
                    Instructor = instructor?.Trim() ?? string.Empty,
                    Schedule = schedule?.Trim() ?? string.Empty,
                    Room = room?.Trim() ?? string.Empty,
                    Capacity = capacity,
                    EnrolledCount = 0,
                    Status = "Active"
                };

                _context.Courses.Add(course);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Course created: {Code}", course.Code);
                return (true, new List<string>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating course");
                return (false, new List<string> { "An error occurred while creating the course." });
            }
        }

        public async Task<(bool Success, List<string> Errors)> DeleteCourseAsync(int id)
        {
            try
            {
                var course = await _context.Courses
                    .Include(c => c.StudentCourses)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (course == null)
                    return (false, new List<string> { "Course not found." });

                if (course.StudentCourses.Any())
                    return (false, new List<string> { "Cannot delete a course with enrolled students. Remove enrollments first." });

                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Course deleted: {Id}", id);
                return (true, new List<string>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting course {Id}", id);
                return (false, new List<string> { "An error occurred while deleting the course." });
            }
        }
    }
}
