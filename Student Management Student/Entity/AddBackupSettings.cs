namespace Student_Management_Student.Models
{
    public class BackupSettings
    {
        public int Id { get; set; }

        public bool Enabled { get; set; }

        public string BackupPath { get; set; } = string.Empty;

        public TimeSpan BackupTime { get; set; }

        public string Frequency { get; set; } = "Daily";

        public DayOfWeek? BackupDayOfWeek { get; set; }

        public int? BackupDayOfMonth { get; set; }

        public DateTime? LastBackupAt { get; set; }

        public string? LastBackupStatus { get; set; }

        public string? LastBackupMessage { get; set; }
    }
}