using Microsoft.AspNetCore.Authorization;
using Student_Management_Student.Services;
using System.Security.Claims;

namespace Student_Management_Student.Authorization
{
    public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly IServiceProvider _serviceProvider;
        public PermissionHandler(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return;

            using var scope = _serviceProvider.CreateScope();
            var roleService = scope.ServiceProvider.GetRequiredService<RoleManagementService>();
            if (await roleService.UserHasPermissionAsync(userId, requirement.Permission))
                context.Succeed(requirement);
        }
    }
}
