namespace StudentManagementSystem.Models
{
    public class BackupSettings
    {
        public int Id { get; set; }

        // Enable or disable automatic backups
        public bool Enabled { get; set; }

        // Folder where the .bak file will be stored
        public string BackupPath { get; set; } = string.Empty;

        // Time at which the backup should run
        public TimeSpan BackupTime { get; set; }

        // Daily, Weekly, or Monthly
        public string Frequency { get; set; } = "Daily";

        // Used when Frequency = Weekly
        public DayOfWeek? BackupDayOfWeek { get; set; }

        // Used when Frequency = Monthly
        public int? BackupDayOfMonth { get; set; }

        // Information about the last backup
        public DateTime? LastBackupAt { get; set; }

        public string? LastBackupStatus { get; set; }

        public string? LastBackupMessage { get; set; }
    }
}