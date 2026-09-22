using StudentManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace CRUDWithRazorPages.DAL
{
    public class App_database : IdentityDbContext<AppUser>
    {
        private readonly IHttpContextAccessor? _httpContextAccessor;

        public App_database(DbContextOptions options) : base(options)
        {
        }

        public App_database(
            DbContextOptions options,
            IHttpContextAccessor httpContextAccessor) : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public virtual DbSet<Student> Students { get; set; }
        public virtual DbSet<Course> Courses { get; set; }
        public virtual DbSet<StudentCourse> StudentCourses { get; set; }
        public virtual DbSet<Grade> Grades { get; set; }
        public virtual DbSet<Attendance> Attendances { get; set; }
        public virtual DbSet<Announcement> Announcements { get; set; }
        public virtual DbSet<ClassSchedule> ClassSchedules { get; set; }
        public virtual DbSet<AuditLog> AuditLogs { get; set; }
        public virtual DbSet<Permission> Permissions { get; set; }
        public virtual DbSet<RolePermission> RolePermissions { get; set; }

        // Backup configuration
        public virtual DbSet<BackupSettings> BackupSettings { get; set; }

        public override int SaveChanges()
        {
            AddAuditEntries();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            AddAuditEntries();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void AddAuditEntries()
        {
            var httpUser = _httpContextAccessor?.HttpContext?.User;
            var userId = httpUser?
                .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var userName = httpUser?.Identity?.Name ?? userId ?? "System";

            var entries = ChangeTracker.Entries()
                .Where(e =>
                    e.Entity is not AuditLog &&
                    e.State is EntityState.Added
                        or EntityState.Modified
                        or EntityState.Deleted)
                .ToList();

            foreach (var entry in entries)
            {
                var audit = new AuditLog
                {
                    UserId = userId,
                    UserName = userName,
                    Action = entry.State.ToString(),
                    EntityName = entry.Entity.GetType().Name,
                    EntityId = GetEntityId(entry),
                    Changes = GetChanges(entry),
                    Timestamp = DateTime.UtcNow
                };

                AuditLogs.Add(audit);
            }
        }

        private static string GetEntityId(
            Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry)
        {
            var key = entry.Metadata.FindPrimaryKey();

            if (key == null)
                return "";

            var values = key.Properties
                .Select(p =>
                    entry.Property(p.Name).CurrentValue?.ToString()
                    ?? entry.Property(p.Name).OriginalValue?.ToString()
                    ?? "")
                .ToArray();

            return string.Join(",", values);
        }

        private static string? GetChanges(
            Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry)
        {
            if (entry.State == EntityState.Added)
            {
                var dict = entry.Properties
                    .ToDictionary(
                        p => p.Metadata.Name,
                        p => p.CurrentValue);

                return JsonSerializer.Serialize(dict);
            }

            if (entry.State == EntityState.Deleted)
            {
                var dict = entry.Properties
                    .ToDictionary(
                        p => p.Metadata.Name,
                        p => p.OriginalValue);

                return JsonSerializer.Serialize(dict);
            }

            var changes = new Dictionary<string, object?>();

            foreach (var prop in entry.Properties)
            {
                if (prop.IsModified)
                {
                    changes[prop.Metadata.Name] = new
                    {
                        Old = prop.OriginalValue,
                        New = prop.CurrentValue
                    };
                }
            }

            return changes.Count == 0
                ? null
                : JsonSerializer.Serialize(changes);
        }
    }
}