namespace StudentManagementSystem.Models
{
    /// <summary>
    /// Represents a student's enrollment in a course (junction table)
    /// </summary>
    public class StudentCourse
    {
        /// <summary>
        /// Unique enrollment identifier
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Foreign key to the student (AppUser)
        /// </summary>
        public string StudentId { get; set; } = string.Empty;

        /// <summary>
        /// Foreign key to the course
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Date when the student enrolled in the course
        /// </summary>
        public DateTime EnrollmentDate { get; set; }

        /// <summary>
        /// Final grade for the course (A, B, C, etc.)
        /// </summary>
        public string Grade { get; set; } = string.Empty;

        /// <summary>
        /// Grade points (e.g., 4.0, 3.5, 3.0)
        /// </summary>
        public double? GradePoints { get; set; }

        /// <summary>
        /// Navigation property to the student
        /// </summary>
        public virtual AppUser? Student { get; set; }

        /// <summary>
        /// Navigation property to the course
        /// </summary>
        public virtual Course? Course { get; set; }
    }
}
