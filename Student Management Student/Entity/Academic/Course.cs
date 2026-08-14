namespace StudentManagementSystem.Models
{
    /// <summary>
    /// Represents a course offering
    /// </summary>
    public class Course
    {
        /// <summary>
        /// Unique course identifier
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Course code (e.g., CS101, MATH202)
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Course name/title
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Course description
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Number of credit hours
        /// </summary>
        public int Credits { get; set; }

        /// <summary>
        /// Instructor/Professor name
        /// </summary>
        public string Instructor { get; set; } = string.Empty;

        /// <summary>
        /// Course schedule information
        /// </summary>
        public string Schedule { get; set; } = string.Empty;

        /// <summary>
        /// Classroom/lab room number
        /// </summary>
        public string Room { get; set; } = string.Empty;

        /// <summary>
        /// Course status (Active, Inactive, Archived)
        /// </summary>
        public string Status { get; set; } = "Active";

        /// <summary>
        /// Current number of enrolled students
        /// </summary>
        public int EnrolledCount { get; set; }

        /// <summary>
        /// Maximum capacity for the course
        /// </summary>
        public int Capacity { get; set; }

        /// <summary>
        /// Navigation property for related class schedules
        /// </summary>
        public ICollection<ClassSchedule> ClassSchedules { get; set; } = new List<ClassSchedule>();

        /// <summary>
        /// Navigation property for student enrollments
        /// </summary>
        public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();

        /// <summary>
        /// Navigation property for grades
        /// </summary>
        public ICollection<Grade> Grades { get; set; } = new List<Grade>();

        /// <summary>
        /// Navigation property for attendance records
        /// </summary>
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

        /// <summary>
        /// Navigation property for course announcements
        /// </summary>
        public ICollection<Announcement> Announcements { get; set; } = new List<Announcement>();
    }
}
