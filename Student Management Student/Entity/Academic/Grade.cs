namespace StudentManagementSystem.Models
{
    /// <summary>
    /// Represents a grade/score for a student assessment
    /// </summary>
    public class Grade
    {
        /// <summary>
        /// Unique grade record identifier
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
        /// Name of the assessment (e.g., "Midterm Exam", "Assignment 1")
        /// </summary>
        public string AssessmentName { get; set; } = string.Empty;

        /// <summary>
        /// Type of assessment (Quiz, Assignment, Exam, Lab, Project, etc.)
        /// </summary>
        public string AssessmentType { get; set; } = string.Empty;

        /// <summary>
        /// Student's score on the assessment
        /// </summary>
        public double Score { get; set; }

        /// <summary>
        /// Maximum possible score for the assessment
        /// </summary>
        public double MaxScore { get; set; }

        /// <summary>
        /// Date the grade was recorded
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Optional remarks or feedback from instructor
        /// </summary>
        public string? Remarks { get; set; }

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
