using Microsoft.AspNetCore.Identity;

namespace StudentManagementSystem.Models
{
    /// <summary>
    /// Base application user class that extends ASP.NET Core Identity.
    /// This is the primary user model for authentication and authorization.
    /// </summary>
    public class AppUser : IdentityUser
    {
        /// <summary>
        /// User's first name
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// User's last name
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// User's date of birth
        /// </summary>
        public DateTime DateOfBirth { get; set; }

        /// <summary>
        /// Account creation timestamp (UTC)
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Indicates if the user account is active
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Computed full name property
        /// </summary>
        public string FullName => $"{FirstName} {LastName}";
    }
}
