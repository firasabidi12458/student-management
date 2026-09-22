namespace StudentManagementSystem.Models
{
    public class ClassSchedule
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public string DayOfWeek { get; set; } = string.Empty;
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Room { get; set; } = string.Empty;
        public string Building { get; set; } = string.Empty;
        public Course? Course { get; set; }
    }
}
