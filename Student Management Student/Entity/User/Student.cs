namespace StudentManagementSystem.Models
{
    /// <summary>
    /// Legacy Student model representing student profile information
    /// Note: This model is distinct from AppUser which handles authentication
    /// </summary>
    public class Student
    {
        /// <summary>
        /// Unique student identifier
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Student ID number (enrollment number)
        /// </summary>
        public string StudentNumber { get; set; } = string.Empty;

        /// <summary>
        /// Student's first name
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Student's last name
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Student's email address
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Student's date of birth
        /// </summary>
        public DateTime DateOfBirth { get; set; }

        /// <summary>
        /// Student's phone number
        /// </summary>
        public string Phone { get; set; } = string.Empty;

        /// <summary>
        /// Date when the student enrolled
        /// </summary>
        public DateTime EnrollmentDate { get; set; }

        /// <summary>
        /// Flag indicating if the student account is active
        /// </summary>
        public bool IsActive { get; set; }
    }
}
