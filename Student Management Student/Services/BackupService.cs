using CRUDWithRazorPages.DAL;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;
using System.Security.AccessControl;
using System.Security.Principal;

namespace Student_Management_Student.Services
{
    /// <summary>
    /// Creates SQL Server .bak backups and keeps only the newest file (deletes previous ones to save space).
    /// </summary>
    public class BackupService
    {
        private readonly App_database _db;
        private readonly ILogger<BackupService> _logger;

        public BackupService(App_database db, ILogger<BackupService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<BackupSettings> GetSettingsAsync()
        {
            var s = await _db.BackupSettings.FirstOrDefaultAsync();
            if (s == null)
            {
                s = new BackupSettings
                {
                    Enabled = false,
                    BackupPath = @"C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\Backup",
                    
                    BackupTime = new TimeSpan(2, 0, 0),
                    Frequency = "Daily",
                    BackupDayOfWeek = DayOfWeek.Sunday,
                    BackupDayOfMonth = 1
                };
                _db.BackupSettings.Add(s);
                await _db.SaveChangesAsync();
            }
            return s;
        }

        public async Task SaveSettingsAsync(BackupSettings settings)
        {
            _db.BackupSettings.Update(settings);
            await _db.SaveChangesAsync();
        }

        public async Task<(bool Success, string Message)> RunBackupAsync()
        {
            var settings = await GetSettingsAsync();

            try
            {
                Directory.CreateDirectory(settings.BackupPath);
                // Ensure SQL Server service account can write there (otherwise BACKUP DATABASE fails with access denied)
                try
                {
                    var dirInfo = new DirectoryInfo(settings.BackupPath);
                    var acl = dirInfo.GetAccessControl();
                    var sqlAccount = new NTAccount(@"NT Service\MSSQL$SQLEXPRESS");
                    acl.AddAccessRule(new FileSystemAccessRule(sqlAccount, FileSystemRights.Modify | FileSystemRights.Synchronize, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
                    dirInfo.SetAccessControl(acl);
                }
                catch { /* best effort — if we can't set ACL, backup will fail with a clear message */ }
            }
            catch (Exception ex)
            {
                return await FailAsync(settings, $"Cannot access backup folder: {ex.Message}");
            }

            var dbName = _db.Database.GetDbConnection().Database;
            // Fixed filename: each new backup overwrites the previous one, so exactly one
            // .bak is ever kept (no delete rights needed — the IIS identity cannot delete
            // files owned by the SQL Server service account).
            var fileName = $"{dbName}.bak";
            var fullPath = Path.Combine(settings.BackupPath, fileName);

            try
            {
                // NOTE: runs on the SQL Server machine; the SQL Server service account must be able to write to BackupPath.
                // dbName comes from our own connection string and quotes are escaped; parameters can't be used for BACKUP file paths.
#pragma warning disable EF1002
                await _db.Database.ExecuteSqlRawAsync(
                    $"BACKUP DATABASE [{dbName}] TO DISK = '{fullPath.Replace("'", "''")}' WITH INIT");
#pragma warning restore EF1002
            }
            catch (Exception ex)
            {
                return await FailAsync(settings, $"Backup failed: {ex.Message}");
            }

            // Best-effort sweep of legacy timestamped backups (fixed name needs no cleanup)
            try
            {
                foreach (var f in new DirectoryInfo(settings.BackupPath).GetFiles($"{dbName}_*.bak"))
                {
                    try { f.Delete(); } catch { /* keep going */ }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Old backup cleanup failed (new backup is safe)");
            }

            settings.LastBackupAt = DateTime.Now;
            settings.LastBackupStatus = "Success";
            settings.LastBackupMessage = fileName;
            await _db.SaveChangesAsync();
            _logger.LogInformation("Backup created: {File}", fullPath);
            return (true, fileName);
        }

        private async Task<(bool, string)> FailAsync(BackupSettings s, string msg)
        {
            s.LastBackupStatus = "Failed";
            s.LastBackupMessage = msg.Length > 500 ? msg[..500] : msg;
            await _db.SaveChangesAsync();
            _logger.LogWarning("Backup failed: {Msg}", msg);
            return (false, msg);
        }
    }
}
