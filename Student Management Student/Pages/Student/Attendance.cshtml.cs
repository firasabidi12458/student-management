using CRUDWithRazorPages.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;

namespace Student_Management_Student.Pages.Student
{
    [Authorize(Policy = "Permission:attendance.view")]
    public class AttendanceModel : PageModel
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly App_database _db;

        public AttendanceModel(UserManager<AppUser> userManager, App_database db)
        {
            _userManager = userManager;
            _db = db;
        }

        public Dictionary<Course, List<Attendance>> AttendanceByCourse { get; set; } = new();
        public int PresentCount  { get; set; }
        public int AbsentCount   { get; set; }
        public int LateCount     { get; set; }
        public int ExcusedCount  { get; set; }
        public int TotalSessions { get; set; }
        public double AttendanceRate { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToPage("/Account/Login");

            var enrollments = await _db.StudentCourses
                .Include(sc => sc.Course)
                .Where(sc => sc.StudentId == user.Id)
                .ToListAsync();

            var allAttendance = await _db.Attendances
                .Include(a => a.Course)
                .Where(a => a.StudentId == user.Id)
                .ToListAsync();

            // Seed sample attendance if none
            if (!allAttendance.Any() && enrollments.Any())
            {
                await SeedSampleAttendanceAsync(user.Id, enrollments);
                allAttendance = await _db.Attendances
                    .Include(a => a.Course)
                    .Where(a => a.StudentId == user.Id)
                    .ToListAsync();
            }

            foreach (var enrollment in enrollments)
            {
                if (enrollment.Course != null)
                {
                    var records = allAttendance.Where(a => a.CourseId == enrollment.CourseId).ToList();
                    AttendanceByCourse[enrollment.Course] = records;
                }
            }

            TotalSessions = allAttendance.Count;
            PresentCount  = allAttendance.Count(a => a.Status == "Present");
            AbsentCount   = allAttendance.Count(a => a.Status == "Absent");
            LateCount     = allAttendance.Count(a => a.Status == "Late");
            ExcusedCount  = allAttendance.Count(a => a.Status == "Excused");
            AttendanceRate = TotalSessions > 0 ? (PresentCount + LateCount) * 100.0 / TotalSessions : 0;

            return Page();
        }

        private async Task SeedSampleAttendanceAsync(string userId, List<StudentCourse> enrollments)
        {
            var statuses = new[] { "Present", "Present", "Present", "Present", "Late", "Absent" };
            var random   = new Random();
            var records  = new List<Attendance>();

            foreach (var enrollment in enrollments.Take(3))
            {
                for (int i = 0; i < 12; i++)
                {
                    records.Add(new Attendance
                    {
                        StudentId = userId,
                        CourseId  = enrollment.CourseId,
                        Date      = DateTime.UtcNow.AddDays(-i * 3),
                        Status    = statuses[random.Next(statuses.Length)],
                        Remarks   = null
                    });
                }
            }

            _db.Attendances.AddRange(records);
            await _db.SaveChangesAsync();
        }
    }
}
