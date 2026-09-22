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
    public class AnnouncementsModel : PageModel
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly App_database _db;

        public AnnouncementsModel(UserManager<AppUser> userManager, App_database db)
        {
            _userManager = userManager;
            _db = db;
        }

        public List<Announcement> Announcements { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToPage("/Account/Login");

            Announcements = await _db.Announcements
                .Include(a => a.Course)
                .Where(a => a.IsActive)
                .OrderByDescending(a => a.PublishedAt)
                .ToListAsync();

            // Seed sample announcements if none
            if (!Announcements.Any())
            {
                await SeedSampleAnnouncementsAsync(user.Id, user.FullName);
                Announcements = await _db.Announcements
                    .Include(a => a.Course)
                    .Where(a => a.IsActive)
                    .OrderByDescending(a => a.PublishedAt)
                    .ToListAsync();
            }

            return Page();
        }

        private async Task SeedSampleAnnouncementsAsync(string authorId, string authorName)
        {
            var announcements = new List<Announcement>
            {
                new()
                {
                    Title        = "⚠️ Midterm Exam Schedule Released",
                    Content      = "The midterm examination schedule has been published. Please check the academic portal for your specific exam dates and rooms. Make sure to bring your student ID and required materials.",
                    AuthorId     = authorId,
                    AuthorName   = "Academic Office",
                    PublishedAt  = DateTime.UtcNow.AddDays(-1),
                    Category     = "Urgent",
                    IsActive     = true
                },
                new()
                {
                    Title        = "Course Registration for Next Semester",
                    Content      = "Course registration for the upcoming semester opens on August 20th. Please consult with your academic advisor before selecting courses. Priority registration is available for senior students.",
                    AuthorId     = authorId,
                    AuthorName   = "Registrar's Office",
                    PublishedAt  = DateTime.UtcNow.AddDays(-3),
                    Category     = "Academic",
                    IsActive     = true
                },
                new()
                {
                    Title        = "Welcome to the New Academic Year 🎓",
                    Content      = "Welcome back, students! We hope you had a restful break. This semester promises to be exciting with new programs, facilities, and opportunities. Do not hesitate to reach out to student services if you need any assistance.",
                    AuthorId     = authorId,
                    AuthorName   = "Dean of Students",
                    PublishedAt  = DateTime.UtcNow.AddDays(-7),
                    Category     = "General",
                    IsActive     = true
                },
                new()
                {
                    Title        = "Annual Sports Day — Save the Date! 🏆",
                    Content      = "Our Annual Sports Day will be held on September 15th on the main campus grounds. All students are encouraged to participate. Registration for sports teams opens next Monday. Prizes and refreshments will be provided.",
                    AuthorId     = authorId,
                    AuthorName   = "Student Affairs",
                    PublishedAt  = DateTime.UtcNow.AddDays(-5),
                    Category     = "Event",
                    IsActive     = true
                },
                new()
                {
                    Title        = "Library Extended Hours",
                    Content      = "During the examination period (August 25 – September 10), the library will be open from 7:00 AM to midnight on weekdays and 9:00 AM to 10:00 PM on weekends.",
                    AuthorId     = authorId,
                    AuthorName   = "Library Services",
                    PublishedAt  = DateTime.UtcNow.AddDays(-2),
                    Category     = "General",
                    IsActive     = true
                }
            };

            _db.Announcements.AddRange(announcements);
            await _db.SaveChangesAsync();
        }
    }
}
