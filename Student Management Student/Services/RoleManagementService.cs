using CRUDWithRazorPages.DAL;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;

namespace Student_Management_Student.Services
{
    public class RoleManagementService
    {
        private readonly App_database _db;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public RoleManagementService(App_database db, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _db = db;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<List<Permission>> GetAllPermissionsAsync() => await _db.Permissions.OrderBy(p => p.Name).ToListAsync();

        public async Task<Dictionary<string, List<int>>> GetRolePermissionsMapAsync()
        {
            var all = await _db.RolePermissions.Include(rp => rp.Permission).ToListAsync();
            return all.GroupBy(rp => rp.RoleId).ToDictionary(g => g.Key, g => g.Select(x => x.PermissionId).ToList());
        }

        public async Task<List<IdentityRole>> GetAllRolesAsync() => await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();

        public async Task<List<(AppUser User, List<string> Roles)>> GetUsersWithRolesAsync()
        {
            var users = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();
            var result = new List<(AppUser, List<string>)>();
            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                result.Add((u, roles.ToList()));
            }
            return result;
        }

        public async Task<(bool Success, List<string> Errors)> SetUserRoleAsync(string userId, string newRole)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return (false, new List<string> { "User not found." });
            if (!await _roleManager.RoleExistsAsync(newRole)) return (false, new List<string> { "Role does not exist." });

            var currentRoles = await _userManager.GetRolesAsync(user);
            var remove = await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!remove.Succeeded) return (false, remove.Errors.Select(e => e.Description).ToList());

            var add = await _userManager.AddToRoleAsync(user, newRole);
            if (!add.Succeeded) return (false, add.Errors.Select(e => e.Description).ToList());

            return (true, new List<string>());
        }

        public async Task<(bool Success, List<string> Errors)> SetRolePermissionsAsync(string roleId, List<int> permissionIds)
        {
            var role = await _roleManager.FindByIdAsync(roleId);
            if (role == null) return (false, new List<string> { "Role not found." });

            var existing = _db.RolePermissions.Where(rp => rp.RoleId == roleId);
            _db.RolePermissions.RemoveRange(existing);
            await _db.SaveChangesAsync();

            foreach (var pid in permissionIds.Distinct())
            {
                if (!await _db.Permissions.AnyAsync(p => p.Id == pid)) continue;
                _db.RolePermissions.Add(new RolePermission { RoleId = roleId, PermissionId = pid });
            }
            await _db.SaveChangesAsync();
            return (true, new List<string>());
        }

        public async Task<bool> UserHasPermissionAsync(string userId, string permissionName)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;
            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Any()) return false;
            var roleIds = await _db.Roles.Where(r => roles.Contains(r.Name!)).Select(r => r.Id).ToListAsync();
            return await _db.RolePermissions.Include(rp => rp.Permission)
                .AnyAsync(rp => roleIds.Contains(rp.RoleId) && rp.Permission!.Name == permissionName);
        }

        /// <summary>
        /// All permission names granted to a user (single query, for menu rendering)
        /// </summary>
        public async Task<HashSet<string>> GetUserPermissionNamesAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return new HashSet<string>();
            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Any()) return new HashSet<string>();
            var roleIds = await _db.Roles.Where(r => roles.Contains(r.Name!)).Select(r => r.Id).ToListAsync();
            var names = await _db.RolePermissions.Include(rp => rp.Permission)
                .Where(rp => roleIds.Contains(rp.RoleId))
                .Select(rp => rp.Permission!.Name).Distinct().ToListAsync();
            return names.ToHashSet();
        }
    }
}
