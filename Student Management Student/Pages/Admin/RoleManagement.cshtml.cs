using CRUDWithRazorPages.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Student_Management_Student.Services;

namespace Student_Management_Student.Pages.Admin
{
    [Authorize(Policy = "Permission:roles.manage")]
    public class RoleManagementModel : PageModel
    {
        private readonly RoleManagementService _roleService;
        private readonly App_database _db;

        public RoleManagementModel(RoleManagementService roleService, App_database db)
        {
            _roleService = roleService;
            _db = db;
        }

        public List<(StudentManagementSystem.Models.AppUser User, List<string> Roles)> UsersWithRoles { get; set; } = new();
        public List<Microsoft.AspNetCore.Identity.IdentityRole> AllRoles { get; set; } = new();
        public List<StudentManagementSystem.Models.Permission> AllPermissions { get; set; } = new();
        public Dictionary<string, List<int>> RolePermissionsMap { get; set; } = new();

        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            UsersWithRoles = await _roleService.GetUsersWithRolesAsync();
            AllRoles = await _roleService.GetAllRolesAsync();
            AllPermissions = await _roleService.GetAllPermissionsAsync();
            RolePermissionsMap = await _roleService.GetRolePermissionsMapAsync();

            if (TempData["SuccessMessage"] != null) SuccessMessage = TempData["SuccessMessage"]!.ToString();
            if (TempData["ErrorMessage"] != null) ErrorMessage = TempData["ErrorMessage"]!.ToString();
        }

        public async Task<IActionResult> OnPostChangeRoleAsync(string userId, string newRole)
        {
            var (success, errors) = await _roleService.SetUserRoleAsync(userId, newRole);
            if (success) TempData["SuccessMessage"] = $"Role changed to {newRole}.";
            else TempData["ErrorMessage"] = string.Join("; ", errors);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUpdatePermissionsAsync(string roleId, List<int> permissionIds)
        {
            permissionIds ??= new List<int>();
            var (success, errors) = await _roleService.SetRolePermissionsAsync(roleId, permissionIds);
            if (success) TempData["SuccessMessage"] = "Permissions updated.";
            else TempData["ErrorMessage"] = string.Join("; ", errors);
            return RedirectToPage();
        }
    }
}
