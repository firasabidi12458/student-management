using StudentManagementSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CRUDWithRazorPages.DAL
{
    public class App_database : IdentityDbContext<AppUser>
    {
        public App_database(DbContextOptions options) : base(options)
        {
        }

        public virtual DbSet<Student> Students { get; set; }
        public virtual DbSet<Course> Courses { get; set; }
        public virtual DbSet<StudentCourse> StudentCourses { get; set; }
        public virtual DbSet<Grade> Grades { get; set; }
        public virtual DbSet<Attendance> Attendances { get; set; }
        public virtual DbSet<Announcement> Announcements { get; set; }
        public virtual DbSet<ClassSchedule> ClassSchedules { get; set; }
    }
}

