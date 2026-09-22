namespace StudentManagementSystem.Models
{
    public class AuditLog
    {
        public int Id { get; set; }

        /// <summary>Who performed the action</summary>
        public string? UserId { get; set; }
        public string? UserName { get; set; }

        /// <summary>Added / Modified / Deleted</summary>
        public string Action { get; set; } = string.Empty;

        /// <summary>EF entity name (Course, Student, Grade...)</summary>
        public string EntityName { get; set; } = string.Empty;

        /// <summary>Primary key value of the entity</summary>
        public string EntityId { get; set; } = string.Empty;

        /// <summary>JSON or text describing property changes</summary>
        public string? Changes { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
