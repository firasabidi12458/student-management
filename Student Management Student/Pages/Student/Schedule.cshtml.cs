using CRUDWithRazorPages.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;

namespace Student_Management_Student.Pages.Student
{
    [Authorize]
    public class ScheduleModel : PageModel
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly App_database _db;

        public ScheduleModel(UserManager<AppUser> userManager, App_database db)
        {
            _userManager = userManager;
            _db = db;
        }

        public List<ClassScheduleItem> WeeklySchedule { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToPage("/Account/Login");

            // Get enrolled courses with their schedules
            var enrollments = await _db.StudentCourses
                .Include(sc => sc.Course)
                .Where(sc => sc.StudentId == user.Id)
                .ToListAsync();

            var courseIds = enrollments.Select(e => e.CourseId).ToList();

            // Get all schedules for enrolled courses
            var schedules = await _db.ClassSchedules
                .Include(cs => cs.Course)
                .Where(cs => courseIds.Contains(cs.CourseId))
                .OrderBy(cs => GetDayOrder(cs.DayOfWeek))
                .ThenBy(cs => cs.StartTime)
                .ToListAsync();

            // Convert to ScheduleItem objects with color coding
            WeeklySchedule = schedules.Select((s, index) => new ClassScheduleItem
            {
                Id = s.Id,
                CourseCode = s.Course?.Code ?? "UNKNOWN",
                CourseName = s.Course?.Name ?? "Unknown Course",
                DayOfWeek = s.DayOfWeek,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                Room = s.Room,
                Building = s.Building,
                Instructor = s.Course?.Instructor ?? "TBA",
                ColorClass = GetColorClass(index)
            }).ToList();

            // Seed sample data if no schedules exist
            if (!WeeklySchedule.Any() && courseIds.Any())
            {
                await SeedSampleScheduleAsync(enrollments);
                return await OnGetAsync(); // Reload with new data
            }

            return Page();
        }

        private async Task SeedSampleScheduleAsync(List<StudentCourse> enrollments)
        {
            var schedules = new List<ClassSchedule>();
            var days = new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" };
            var rooms = new[] { "Room 101", "Room 202", "Lab A", "Auditorium", "Room 305" };

            foreach (var enrollment in enrollments)
            {
                var course = enrollment.Course;
                if (course == null) continue;

                // Create 2-3 random schedule entries per course
                var scheduleCount = Random.Shared.Next(2, 4);
                for (int i = 0; i < scheduleCount; i++)
                {
                    var day = days[Random.Shared.Next(days.Length)];
                    var hour = Random.Shared.Next(8, 17); // 8 AM to 5 PM

                    schedules.Add(new ClassSchedule
                    {
                        CourseId = course.Id,
                        DayOfWeek = day,
                        StartTime = new TimeSpan(hour, 0, 0),
                        EndTime = new TimeSpan(hour + 1, 30, 0),
                        Room = rooms[Random.Shared.Next(rooms.Length)],
                        Building = $"Building {(char)('A' + Random.Shared.Next(5))}",
                    });
                }
            }

            _db.ClassSchedules.AddRange(schedules);
            await _db.SaveChangesAsync();
        }

        private int GetDayOrder(string day) => day switch
        {
            "Monday" => 1,
            "Tuesday" => 2,
            "Wednesday" => 3,
            "Thursday" => 4,
            "Friday" => 5,
            "Saturday" => 6,
            "Sunday" => 7,
            _ => 8
        };

        private string GetColorClass(int index)
        {
            var colors = new[] { "blue", "purple", "cyan", "green", "amber", "red" };
            return colors[index % colors.Length];
        }
    }

    public class ClassScheduleItem
    {
        public int Id { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public string DayOfWeek { get; set; } = string.Empty;
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Room { get; set; } = string.Empty;
        public string Building { get; set; } = string.Empty;
        public string Instructor { get; set; } = string.Empty;
        public string ColorClass { get; set; } = string.Empty;

        public string FormattedTime => $"{StartTime:hh\\:mm}-{EndTime:hh\\:mm}";
        public string FormattedLocation => $"{Building} - {Room}";
    }
}
