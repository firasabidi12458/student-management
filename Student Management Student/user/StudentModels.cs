namespace StudentManagementSystem.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Credits { get; set; }
        public string Instructor { get; set; } = string.Empty;
        public string Schedule { get; set; } = string.Empty;
        public string Room { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
        public int EnrolledCount { get; set; }
        public int Capacity { get; set; }
    }

    public class StudentCourse
    {
        public int Id { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public string Grade { get; set; } = string.Empty;
        public double? GradePoints { get; set; }
        public AppUser? Student { get; set; }
        public Course? Course { get; set; }
    }

    public class Grade
    {
        public int Id { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public string AssessmentName { get; set; } = string.Empty;
        public string AssessmentType { get; set; } = string.Empty; // Quiz, Assignment, Exam, Lab
        public double Score { get; set; }
        public double MaxScore { get; set; }
        public DateTime Date { get; set; }
        public string? Remarks { get; set; }
        public AppUser? Student { get; set; }
        public Course? Course { get; set; }
    }

    public class Attendance
    {
        public int Id { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; } = string.Empty; // Present, Absent, Late, Excused
        public string? Remarks { get; set; }
        public AppUser? Student { get; set; }
        public Course? Course { get; set; }
    }

    public class Announcement
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string AuthorId { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public DateTime PublishedAt { get; set; }
        public string Category { get; set; } = "General"; // General, Academic, Event, Urgent
        public bool IsActive { get; set; } = true;
        public int? CourseId { get; set; }
        public Course? Course { get; set; }
    }
}
