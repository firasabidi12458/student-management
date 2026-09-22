using CRUDWithRazorPages.DAL;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;

namespace Student_Management_Student.Services
{
    /// <summary>
    /// Service for teacher-specific dashboard and academic operations
    /// </summary>
    public class TeacherService
    {
        private readonly App_database _context;
        private readonly ILogger<TeacherService> _logger;

        public TeacherService(App_database context, ILogger<TeacherService> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Get all courses taught by a specific teacher
        /// </summary>
        public async Task<List<Course>> GetTeacherCoursesAsync(string teacherName)
        {
            try
            {
                return await _context.Courses
                    .Where(c => c.Instructor == teacherName && c.Status == "Active")
                    .OrderBy(c => c.Code)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving courses for teacher {TeacherName}", teacherName);
                return new List<Course>();
            }
        }

        /// <summary>
        /// Get total number of students enrolled in teacher's courses
        /// </summary>
        public async Task<int> GetTotalStudentsAsync(string teacherName)
        {
            try
            {
                var teacherCourses = await _context.Courses
                    .Where(c => c.Instructor == teacherName)
                    .Select(c => c.Id)
                    .ToListAsync();

                return await _context.StudentCourses
                    .Where(sc => teacherCourses.Contains(sc.CourseId))
                    .Select(sc => sc.StudentId)
                    .Distinct()
                    .CountAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error counting students for teacher {TeacherName}", teacherName);
                return 0;
            }
        }

        /// <summary>
        /// Get upcoming class schedules for a teacher's courses
        /// </summary>
        public async Task<List<ClassSchedule>> GetUpcomingSchedulesAsync(string teacherName)
        {
            try
            {
                var teacherCourseIds = await _context.Courses
                    .Where(c => c.Instructor == teacherName)
                    .Select(c => c.Id)
                    .ToListAsync();

                return await _context.ClassSchedules
                    .Where(cs => teacherCourseIds.Contains(cs.CourseId))
                    .OrderBy(cs => cs.DayOfWeek)
                    .ThenBy(cs => cs.StartTime)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving schedules for teacher {TeacherName}", teacherName);
                return new List<ClassSchedule>();
            }
        }

        /// <summary>
        /// Get today's class schedules for a teacher's courses
        /// </summary>
        public async Task<List<ClassSchedule>> GetTodayClassesAsync(string teacherName)
        {
            try
            {
                var today = DateTime.Now.DayOfWeek.ToString();
                var teacherCourseIds = await _context.Courses
                    .Where(c => c.Instructor == teacherName)
                    .Select(c => c.Id)
                    .ToListAsync();

                return await _context.ClassSchedules
                    .Where(cs => teacherCourseIds.Contains(cs.CourseId) && cs.DayOfWeek == today)
                    .Include(cs => cs.Course)
                    .OrderBy(cs => cs.StartTime)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving today's classes for teacher {TeacherName}", teacherName);
                return new List<ClassSchedule>();
            }
        }

        /// <summary>
        /// Get recent grades for a teacher's courses
        /// </summary>
        public async Task<List<Grade>> GetRecentGradesAsync(string teacherName, int count = 10)
        {
            try
            {
                var teacherCourseIds = await _context.Courses
                    .Where(c => c.Instructor == teacherName)
                    .Select(c => c.Id)
                    .ToListAsync();

                return await _context.Grades
                    .Where(g => teacherCourseIds.Contains(g.CourseId))
                    .OrderByDescending(g => g.Id)
                    .Take(count)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving grades for teacher {TeacherName}", teacherName);
                return new List<Grade>();
            }
        }

        /// <summary>
        /// Get attendance summary for a teacher's courses
        /// </summary>
        public async Task<Dictionary<string, int>> GetAttendanceSummaryAsync(string teacherName)
        {
            try
            {
                var teacherCourseIds = await _context.Courses
                    .Where(c => c.Instructor == teacherName)
                    .Select(c => c.Id)
                    .ToListAsync();

                var attendances = await _context.Attendances
                    .Where(a => teacherCourseIds.Contains(a.CourseId))
                    .ToListAsync();

                return attendances
                    .GroupBy(a => a.Status)
                    .ToDictionary(g => g.Key, g => g.Count());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving attendance for teacher {TeacherName}", teacherName);
                return new Dictionary<string, int>();
            }
        }

        /// <summary>
        /// Get course with student enrollment details
        /// </summary>
        public async Task<Course?> GetCourseWithStudentsAsync(int courseId)
        {
            try
            {
                return await _context.Courses
                    .Include(c => c.StudentCourses)
                    .ThenInclude(sc => sc.Student)
                    .FirstOrDefaultAsync(c => c.Id == courseId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving course {CourseId} with students", courseId);
                return null;
            }
        }
    }
}
