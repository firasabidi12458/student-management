using System;
using System.Collections.Generic;

namespace StudentManagementSystem.Models
{
    public class Teacher
    {
        public int Id { get; set; }

        // Link to identity user (AppUser). Use roles/claims for authorization.
        public string AppUserId { get; set; } = string.Empty;
        public AppUser? User { get; set; }

        public string Title { get; set; } = string.Empty;         // e.g., "Professor", "Lecturer"
        public string Department { get; set; } = string.Empty;
        public string Office { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public DateTime HireDate { get; set; } = DateTime.UtcNow;
        public string ProfilePictureUrl { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        // Navigation: courses this teacher is responsible for
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}