using CRUDWithRazorPages.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;
using Student_Management_Student.Authorization;
using Student_Management_Student.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddHttpContextAccessor();
builder.Services.AddRazorPages();

builder.Services.AddDbContext<App_database>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlServerOptionsAction: sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null);
        }
    )
);

// Register ASP.NET Core Identity
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;

    // Lockout disabled - no account lockout on failed password attempts
    options.Lockout.AllowedForNewUsers = false;

    // User settings
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<App_database>()
.AddDefaultTokenProviders();

// Register custom services
builder.Services.AddScoped<AdminUserService>();
builder.Services.AddScoped<AdminCourseService>();
builder.Services.AddScoped<TeacherService>();
builder.Services.AddScoped<RoleManagementService>();
builder.Services.AddScoped<BackupService>();
builder.Services.AddHostedService<BackupSchedulerService>();
builder.Services.AddScoped<IAuthorizationHandler, PermissionHandler>();
builder.Services.AddAuthorization(options =>
{
    var perms = new[] { "users.view","users.manage","courses.view","courses.manage","grades.view","grades.manage","attendance.view","attendance.manage","stats.view","audit.view","roles.manage","backup.manage" };
    foreach (var p in perms)
        options.AddPolicy($"Permission:{p}", policy => policy.Requirements.Add(new PermissionRequirement(p)));
});

// Configure cookie paths
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/AccessDenied";
});

var app = builder.Build();

// Apply pending migrations with retry so IIS auto-start waits for SQL Server after reboot
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<App_database>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    const int maxAttempts = 10;
    for (int attempt = 1; attempt <= maxAttempts; attempt++)
    {
        try
        {
            await db.Database.MigrateAsync();
            break;
        }
        catch (Exception ex) when (attempt < maxAttempts)
        {
            logger.LogWarning(ex, "Database not ready, retry {Attempt}/{Max} in 5s...", attempt, maxAttempts);
            await Task.Delay(TimeSpan.FromSeconds(5));
        }
    }

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

    var roles = new[] { "Admin", "Teacher", "Student" };

    // Create roles if they don't exist
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    // Seed permissions and role-permission mappings
    var permissionDefs = new[]
    {
        new Permission { Name = "users.view", DisplayName = "View Users", Description = "Can view user list" },
        new Permission { Name = "users.manage", DisplayName = "Manage Users", Description = "Can create/edit/delete users" },
        new Permission { Name = "courses.view", DisplayName = "View Courses", Description = "Can view courses" },
        new Permission { Name = "courses.manage", DisplayName = "Manage Courses", Description = "Can create/edit/delete courses" },
        new Permission { Name = "grades.view", DisplayName = "View Grades", Description = "Can view grades" },
        new Permission { Name = "grades.manage", DisplayName = "Manage Grades", Description = "Can manage grades" },
        new Permission { Name = "attendance.view", DisplayName = "View Attendance", Description = "Can view attendance" },
        new Permission { Name = "attendance.manage", DisplayName = "Manage Attendance", Description = "Can manage attendance" },
        new Permission { Name = "stats.view", DisplayName = "View Stats", Description = "Can view statistics" },
        new Permission { Name = "audit.view", DisplayName = "View Audit Log", Description = "Can view audit trail" },
        new Permission { Name = "roles.manage", DisplayName = "Manage Roles", Description = "Can manage roles and permissions" },
        new Permission { Name = "backup.manage", DisplayName = "Manage Backups", Description = "Can configure and run database backups" },
    };
    var newlyCreatedPerms = new List<Permission>();
    foreach (var perm in permissionDefs)
    {
        if (!await db.Permissions.AnyAsync(p => p.Name == perm.Name))
        {
            db.Permissions.Add(perm);
            newlyCreatedPerms.Add(perm);
        }
    }
    await db.SaveChangesAsync();

    // Brand-new permissions are granted to Admin by default (existing mappings stay admin-owned)
    var adminRoleForPerms = await roleManager.FindByNameAsync("Admin");
    if (adminRoleForPerms != null)
    {
        foreach (var perm in newlyCreatedPerms)
        {
            if (!await db.RolePermissions.AnyAsync(rp => rp.RoleId == adminRoleForPerms.Id && rp.PermissionId == perm.Id))
                db.RolePermissions.Add(new RolePermission { RoleId = adminRoleForPerms.Id, PermissionId = perm.Id });
        }
        await db.SaveChangesAsync();
    }

    var rolePermMap = new Dictionary<string, string[]>
    {
        ["Admin"] = permissionDefs.Select(p => p.Name).ToArray(),
        ["Teacher"] = new[] { "courses.view", "grades.view", "grades.manage", "attendance.view", "attendance.manage", "stats.view", "users.view" },
        ["Student"] = new[] { "courses.view", "grades.view", "attendance.view" }
    };
    foreach (var kv in rolePermMap)
    {
        var role = await roleManager.FindByNameAsync(kv.Key);
        if (role == null) continue;
        // Seed defaults ONLY for roles never configured by admin.
        // If any mapping exists, the admin owns this role's permissions — leave them alone.
        if (await db.RolePermissions.AnyAsync(rp => rp.RoleId == role.Id))
            continue;
        foreach (var permName in kv.Value)
        {
            var perm = await db.Permissions.FirstOrDefaultAsync(p => p.Name == permName);
            if (perm == null) continue;
            if (!await db.RolePermissions.AnyAsync(rp => rp.RoleId == role.Id && rp.PermissionId == perm.Id))
            {
                db.RolePermissions.Add(new RolePermission { RoleId = role.Id, PermissionId = perm.Id });
            }
        }
    }
    await db.SaveChangesAsync();

    // Create default admin user if it doesn't exist
    var adminEmail = "admin@example.com";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        var newAdmin = new AppUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FirstName = "Admin",
            LastName = "User",
            DateOfBirth = new DateTime(2000, 1, 1),
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(newAdmin, "Admin@123");

        if (result.Succeeded)
        {
            // Assign Admin role
            await userManager.AddToRoleAsync(newAdmin, "Admin");
        }
    }
}

// Configure the HTTP request pipeline.
var selfHosted = Environment.GetEnvironmentVariable("SMS_SELF_HOSTED") == "1";
if (!app.Environment.IsDevelopment() && !selfHosted)
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

if (!selfHosted)
{
    app.UseHttpsRedirection();
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
