using CRUDWithRazorPages.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;

namespace Student_Management_Student.Pages.Student
{
    [Authorize(Policy = "Permission:grades.view")]
    public class GradesModel : PageModel
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly App_database _db;

        public GradesModel(UserManager<AppUser> userManager, App_database db)
        {
            _userManager = userManager;
            _db = db;
        }

        public Dictionary<Course, List<Grade>> GradesByCourse { get; set; } = new();
        public double OverallAverage { get; set; }
        public double HighestScore { get; set; }
        public int TotalAssessments { get; set; }
        public double GpaEquivalent { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToPage("/Account/Login");

            // Load enrolled courses
            var enrollments = await _db.StudentCourses
                .Include(sc => sc.Course)
                .Where(sc => sc.StudentId == user.Id)
                .ToListAsync();

            // Load all grades for this student
            var allGrades = await _db.Grades
                .Include(g => g.Course)
                .Where(g => g.StudentId == user.Id)
                .ToListAsync();

            // Seed sample grades if none
            if (!allGrades.Any() && enrollments.Any())
            {
                await SeedSampleGradesAsync(user.Id, enrollments);
                allGrades = await _db.Grades
                    .Include(g => g.Course)
                    .Where(g => g.StudentId == user.Id)
                    .ToListAsync();
            }

            // Group by course
            foreach (var enrollment in enrollments)
            {
                if (enrollment.Course != null)
                {
                    var courseGrades = allGrades.Where(g => g.CourseId == enrollment.CourseId).ToList();
                    GradesByCourse[enrollment.Course] = courseGrades;
                }
            }

            var allScores = allGrades.Select(g => g.Score / g.MaxScore * 100).ToList();
            OverallAverage = allScores.Any() ? allScores.Average() : 0;
            HighestScore   = allScores.Any() ? allScores.Max()     : 0;
            TotalAssessments = allGrades.Count;
            GpaEquivalent = OverallAverage >= 90 ? 4.0 :
                            OverallAverage >= 80 ? 3.3 :
                            OverallAverage >= 70 ? 2.7 :
                            OverallAverage >= 60 ? 2.0 : 1.0;

            return Page();
        }

        private async Task SeedSampleGradesAsync(string userId, List<StudentCourse> enrollments)
        {
            var random = new Random();
            var types  = new[] { "Quiz", "Assignment", "Exam", "Lab" };
            var grades = new List<Grade>();

            foreach (var enrollment in enrollments.Take(3))
            {
                for (int i = 1; i <= 4; i++)
                {
                    grades.Add(new Grade
                    {
                        StudentId      = userId,
                        CourseId       = enrollment.CourseId,
                        AssessmentName = $"{types[i - 1]} {i}",
                        AssessmentType = types[i - 1],
                        Score          = random.Next(55, 100),
                        MaxScore       = 100,
                        Date           = DateTime.UtcNow.AddDays(-random.Next(1, 60)),
                        Remarks        = i == 3 ? "Midterm exam" : null
                    });
                }
            }

            _db.Grades.AddRange(grades);
            await _db.SaveChangesAsync();
        }
    }
}
