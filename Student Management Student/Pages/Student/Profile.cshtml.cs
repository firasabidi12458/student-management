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
    public class ProfileModel : PageModel
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly App_database _db;

        public ProfileModel(UserManager<AppUser> userManager, App_database db)
        {
            _userManager = userManager;
            _db = db;
        }

        public AppUser? CurrentUser { get; set; }
        public StudentManagementSystem.Models.Student? StudentRecord { get; set; }
        public string Initials { get; set; } = string.Empty;
        public int CoursesCount { get; set; }
        public double Gpa { get; set; }
        public double AttendanceRate { get; set; }
        public int TotalCredits { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            CurrentUser = await _userManager.GetUserAsync(User);
            if (CurrentUser == null)
                return RedirectToPage("/Account/Login");

            Initials = ((CurrentUser.FirstName?.Length > 0 ? CurrentUser.FirstName[0].ToString() : "") +
                        (CurrentUser.LastName?.Length  > 0 ? CurrentUser.LastName[0].ToString()  : "")).ToUpper();

            // Fetch Student record from Students table
            StudentRecord = await _db.Students
                .FirstOrDefaultAsync(s => s.Email == CurrentUser.Email);

            var enrollments = await _db.StudentCourses
                .Include(sc => sc.Course)
                .Where(sc => sc.StudentId == CurrentUser.Id)
                .ToListAsync();

            CoursesCount = enrollments.Count;
            TotalCredits = enrollments.Sum(e => e.Course?.Credits ?? 0);

            var gradePoints = enrollments
                .Where(e => e.GradePoints.HasValue)
                .Select(e => e.GradePoints!.Value)
                .ToList();
            Gpa = gradePoints.Any() ? gradePoints.Average() : 0.0;

            var attendance = await _db.Attendances
                .Where(a => a.StudentId == CurrentUser.Id)
                .ToListAsync();
            var total   = attendance.Count;
            var present = attendance.Count(a => a.Status == "Present" || a.Status == "Late");
            AttendanceRate = total > 0 ? present * 100.0 / total : 0;

            return Page();
        }
    }
}
