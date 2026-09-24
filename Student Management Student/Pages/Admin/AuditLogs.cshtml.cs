using CRUDWithRazorPages.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Student_Management_Student.Pages.Admin
{
    [Authorize(Policy = "Permission:audit.view")]
    public class AuditLogsModel : PageModel
    {
        private readonly App_database _db;

        public AuditLogsModel(App_database db) => _db = db;

        public List<AuditLogView> Logs { get; set; } = new();
        public string? FilterAction { get; set; }
        public string? FilterEntity { get; set; }

        public async Task<IActionResult> OnPostClearAsync()
        {
            await _db.AuditLogs.ExecuteDeleteAsync();
            return RedirectToPage();
        }

        public async Task OnGetAsync(string? action, string? entity)
        {
            FilterAction = action;
            FilterEntity = entity;
            var q = _db.AuditLogs.AsNoTracking().OrderByDescending(a => a.Timestamp).AsQueryable();
            if (!string.IsNullOrWhiteSpace(action)) q = q.Where(a => a.Action == action);
            if (!string.IsNullOrWhiteSpace(entity)) q = q.Where(a => a.EntityName == entity);
            var logs = await q.Take(200).ToListAsync();

            // Enrich AppUser logs with real role (Student/Teacher/Admin)
            var userIds = logs.Where(l => l.EntityName == "AppUser").Select(l => l.EntityId).Distinct().ToList();
            var roleMap = new Dictionary<string, string>();
            if (userIds.Any())
            {
                var userRoles = await (from ur in _db.UserRoles
                                       join r in _db.Roles on ur.RoleId equals r.Id
                                       where userIds.Contains(ur.UserId)
                                       select new { ur.UserId, r.Name }).ToListAsync();
                roleMap = userRoles.GroupBy(x => x.UserId).ToDictionary(g => g.Key, g => g.First().Name ?? "User");
            }

            Logs = logs.Select(l => new AuditLogView
            {
                Id = l.Id,
                Timestamp = l.Timestamp,
                UserName = l.UserName,
                Action = l.Action,
                EntityName = l.EntityName == "AppUser" && roleMap.TryGetValue(l.EntityId, out var role) ? $"User ({role})" : l.EntityName == "AppUser" ? "User" : l.EntityName,
                EntityId = l.EntityId,
                Changes = l.Changes
            }).ToList();
        }
    }

    public class AuditLogView
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        public string? UserName { get; set; }
        public string Action { get; set; } = "";
        public string EntityName { get; set; } = "";
        public string EntityId { get; set; } = "";
        public string? Changes { get; set; }
    }
}
