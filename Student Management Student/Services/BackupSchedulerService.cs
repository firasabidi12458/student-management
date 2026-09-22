namespace Student_Management_Student.Services
{
    /// <summary>
    /// Background worker: every minute checks if a scheduled backup is due
    /// (Enabled + Frequency Daily/Weekly/Monthly + BackupTime passed + not already ran today).
    /// </summary>
    public class BackupSchedulerService : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly ILogger<BackupSchedulerService> _logger;

        public BackupSchedulerService(IServiceProvider services, ILogger<BackupSchedulerService> logger)
        {
            _services = services;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _services.CreateScope();
                    var backup = scope.ServiceProvider.GetRequiredService<BackupService>();
                    var s = await backup.GetSettingsAsync();
                    if (s.Enabled && IsDue(s))
                    {
                        _logger.LogInformation("Scheduled backup due ({Frequency}), running...", s.Frequency);
                        var (ok, msg) = await backup.RunBackupAsync();
                        _logger.LogInformation("Scheduled backup finished: {Ok} {Msg}", ok, msg);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Backup scheduler error");
                }
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }

        private static bool IsDue(StudentManagementSystem.Models.BackupSettings s)
        {
            var now = DateTime.Now;
            // Due datetime for today (null when today is not a scheduled day)
            DateTime? due = s.Frequency switch
            {
                "Weekly" => now.DayOfWeek == (s.BackupDayOfWeek ?? DayOfWeek.Sunday)
                    ? now.Date.Add(s.BackupTime) : null,
                "Monthly" => now.Day == Math.Min(s.BackupDayOfMonth ?? 1, DateTime.DaysInMonth(now.Year, now.Month))
                    ? now.Date.Add(s.BackupTime) : null,
                _ => now.Date.Add(s.BackupTime) // Daily
            };
            if (due == null || now < due.Value) return false;
            // Run when no backup exists yet, or the last one is older than this due time
            // (so changing the time forward re-arms today's backup instead of skipping it)
            return !s.LastBackupAt.HasValue || s.LastBackupAt.Value < due.Value;
        }
    }
}
