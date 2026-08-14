namespace StudentManagementSystem.Models
{
    /// <summary>
    /// Represents a class schedule/timetable entry for a course
    /// </summary>
    public class ClassSchedule
    {
        /// <summary>
        /// Unique schedule record identifier
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Foreign key to the course
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Day of the week (Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday)
        /// </summary>
        public string DayOfWeek { get; set; } = string.Empty;

        /// <summary>
        /// Class start time
        /// </summary>
        public TimeSpan StartTime { get; set; }

        /// <summary>
        /// Class end time
        /// </summary>
        public TimeSpan EndTime { get; set; }

        /// <summary>
        /// Classroom/lab room number
        /// </summary>
        public string Room { get; set; } = string.Empty;

        /// <summary>
        /// Building name or code
        /// </summary>
        public string Building { get; set; } = string.Empty;

        /// <summary>
        /// Navigation property to the course
        /// </summary>
        public virtual Course? Course { get; set; }
    }
}
