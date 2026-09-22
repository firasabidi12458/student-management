# Student Management System

A role-based web application built with **ASP.NET Core Razor Pages** and **Entity Framework Core** for managing students, teachers, courses, grades, and attendance.

---

## Table of Contents

1. [Overview](#overview)
2. [Technology Stack](#technology-stack)
3. [Architecture](#architecture)
4. [Authentication & Authorization](#authentication--authorization)
5. [User Roles](#user-roles)
6. [Database Schema](#database-schema)
7. [How the App Works](#how-the-app-works)
8. [Role-Based Access Control](#role-based-access-control)
9. [Getting Started](#getting-started)
10. [Default Credentials](#default-credentials)

---

## Overview

This application provides three distinct portals:

| Portal             | Purpose                                                                              |
| ------------------ | ------------------------------------------------------------------------------------ |
| **Student Portal** | View profile, courses, grades, attendance, schedule, and announcements               |
| **Teacher Portal** | Manage courses, view students, record grades, track attendance, view schedule        |
| **Admin Portal**   | Full system management — create users, add courses, view statistics, manage all data |

---

## Technology Stack

| Component          | Technology                            |
| ------------------ | ------------------------------------- |
| **Framework**      | ASP.NET Core 8.0 (Razor Pages)        |
| **Authentication** | ASP.NET Core Identity                 |
| **Database**       | SQL Server (Entity Framework Core)    |
| **UI**             | Bootstrap 5 + Custom CSS (Dark Theme) |
| **Language**       | C#                                    |

---

## Architecture

```
Student Management Student/
├── Database/
│   └── App_database.cs              # DbContext (Identity + custom entities)
├── Entity/
│   ├── User/
│   │   ├── AppUser.cs               # Base user (extends IdentityUser)
│   │   ├── Student.cs               # Student profile entity
│   │   └── Admin.cs                 # Admin profile entity
│   └── Academic/
│       ├── Course.cs
│       ├── Grade.cs
│       ├── Attendance.cs
│       ├── ClassSchedule.cs
│       └── StudentCourse.cs
├── Services/
│   ├── AdminUserService.cs          # Admin user management logic
│   ├── AdminCourseService.cs        # Admin course management logic
│   └── TeacherService.cs            # Teacher-specific operations
├── Pages/
│   ├── Account/
│   │   ├── Login.cshtml(.cs)        # Login page
│   │   ├── Register.cshtml(.cs)     # Registration (Student only)
│   │   └── Logout.cshtml(.cs)
│   ├── Admin/                       # Admin-only pages
│   ├── Teacher/                     # Teacher-only pages
│   ├── Student/                     # Student-only pages
│   ├── Dashboard.cshtml(.cs)        # Role-aware main dashboard
│   └── Shared/
│       └── _MainLayout.cshtml       # Main layout with role-aware sidebar
└── Program.cs                       # App startup, role seeding, DI
```

---

## Authentication & Authorization

### How It Works

The app uses **ASP.NET Core Identity** for authentication and role-based authorization.

#### 1. Identity Setup (`Program.cs`)

```csharp
builder.Services.AddIdentity<AppUser, IdentityRole>(options => { ... })
    .AddEntityFrameworkStores<App_database>()
    .AddDefaultTokenProviders();
```

- `AppUser` is the custom user class that extends `IdentityUser`
- `IdentityRole` provides built-in role management
- `App_database` is the `IdentityDbContext` that stores users, roles, and claims

#### 2. Role Seeding (`Program.cs`)

On app startup, three roles are automatically created if they don't exist:

```csharp
var roles = new[] { "Admin", "Teacher", "Student" };
foreach (var role in roles)
{
    if (!await roleManager.RoleExistsAsync(role))
        await roleManager.CreateAsync(new IdentityRole(role));
}
```

A default admin user is also seeded:

| Field    | Value               |
| -------- | ------------------- |
| Email    | `admin@example.com` |
| Password | `Admin@123`         |
| Role     | Admin               |

#### 3. Login Flow (`Login.cshtml.cs`)

```
User enters credentials
        ↓
PasswordSignInAsync() validates email + password
        ↓
If successful → RedirectByRoleAsync()
        ↓
    ┌───────┴───────┐
    ↓               ↓
Admin?           Teacher?        Student?
    ↓               ↓               ↓
/Admin/        /Teacher/        /Dashboard
Dashboard      Dashboard
```

The [`RedirectByRoleAsync()`](Student Management Student/Pages/Account/Login.cshtml.cs:81) method queries the user's roles from the database and redirects accordingly.

---

## User Roles

### Role Assignment

| Role        | How Assigned                                                |
| ----------- | ----------------------------------------------------------- |
| **Admin**   | Seeded at startup; can also be assigned via Admin Panel     |
| **Teacher** | Created by Admin via `/Admin/AddTeacher`                    |
| **Student** | Self-registered via `/Account/Register` or created by Admin |

### Role Storage

Roles are stored in the ASP.NET Core Identity `AspNetRoles` table, and user-role mappings are stored in `AspNetUserRoles`. The app uses `UserManager<AppUser>.GetRolesAsync()` to retrieve a user's roles at runtime.

---

## Database Schema

### Core Identity Tables (managed by ASP.NET Core Identity)

| Table              | Purpose                                   |
| ------------------ | ----------------------------------------- |
| `AspNetUsers`      | User accounts (maps to `AppUser`)         |
| `AspNetRoles`      | Available roles (Admin, Teacher, Student) |
| `AspNetUserRoles`  | User-to-role mappings                     |
| `AspNetUserClaims` | User claims                               |
| `AspNetUserLogins` | External login providers                  |
| `AspNetUserTokens` | Authentication tokens                     |

### Custom Application Tables

| Table            | Entity          | Purpose                               |
| ---------------- | --------------- | ------------------------------------- |
| `Students`       | `Student`       | Student profile details               |
| `Courses`        | `Course`        | Course offerings with instructor      |
| `StudentCourses` | `StudentCourse` | Enrollment records (Student ↔ Course) |
| `Grades`         | `Grade`         | Student grades per course             |
| `Attendances`    | `Attendance`    | Daily attendance records              |
| `Announcements`  | `Announcement`  | School announcements                  |
| `ClassSchedules` | `ClassSchedule` | Weekly class schedule                 |

### Entity Relationships

```
AppUser (IdentityUser)
    ├── 1:N → Student (profile)
    ├── 1:N → Grade (as student)
    ├── 1:N → Attendance (as student)
    └── 1:N → StudentCourse (as student)

Course
    ├── 1:N → StudentCourse
    ├── 1:N → Grade
    ├── 1:N → ClassSchedule
    └── N:1 → AppUser (Instructor)

StudentCourse (join entity)
    ├── N:1 → Student
    └── N:1 → Course
```

---

## How the App Works

### 1. User Registration

- **Students** can self-register at `/Account/Register`
- **Teachers** and **Admins** must be created by an existing Admin

### 2. Login & Redirect

- User logs in at `/Account/Login`
- System validates credentials via `SignInManager.PasswordSignInAsync()`
- On success, [`RedirectByRoleAsync()`](Student Management Student/Pages/Account/Login.cshtml.cs:81) checks the user's roles:
  - Admin → `/Admin/Dashboard`
  - Teacher → `/Teacher/Dashboard`
  - Student → `/Dashboard`

### 3. Role-Based Dashboard

The main [`/Dashboard`](Student Management Student/Pages/Dashboard.cshtml) page is accessible to all authenticated users but shows different content based on role:

| Section                                                       | Student | Teacher | Admin |
| ------------------------------------------------------------- | ------- | ------- | ----- |
| General (Profile, Courses, Announcements)                     | ✅      | ✅      | ✅    |
| Academic (Grades, Attendance, Schedule)                       | ✅      | ❌      | ✅    |
| Teaching (My Courses, Students, Grades, Attendance, Schedule) | ❌      | ✅      | ❌    |
| Administration (Add Student, Add Teacher, etc.)               | ❌      | ❌      | ✅    |

### 4. Sidebar Navigation

The [`_MainLayout.cshtml`](Student Management Student/Pages/Shared/\_MainLayout.cshtml) sidebar dynamically renders navigation items based on the logged-in user's roles:

```csharp
bool isAdmin = myRoles.Contains("Admin");
bool isTeacher = myRoles.Contains("Teacher");
bool isStudent = myRoles.Contains("Student");
```

Only relevant nav items are shown — no locked/disabled buttons.

### 5. Authorization

Pages and actions are protected using the `[Authorize]` and `[Authorize(Roles = "...")]` attributes:

```csharp
[Authorize(Roles = "Teacher")]
public class DashboardModel : PageModel { ... }

[Authorize(Roles = "Admin")]
public class AddTeacherModel : PageModel { ... }
```

If an unauthorized user tries to access a protected page, they are redirected to `/AccessDenied`.

---

## Role-Based Access Control

### Student Access

| Feature            | Access |
| ------------------ | ------ |
| View Profile       | ✅     |
| View Courses       | ✅     |
| View Announcements | ✅     |
| View Grades        | ✅     |
| View Attendance    | ✅     |
| View Schedule      | ✅     |
| Admin Panel        | ❌     |
| Teacher Tools      | ❌     |

### Teacher Access

| Feature            | Access |
| ------------------ | ------ |
| View Profile       | ✅     |
| View Courses       | ✅     |
| View Announcements | ✅     |
| Manage Courses     | ✅     |
| View Students      | ✅     |
| Manage Grades      | ✅     |
| Manage Attendance  | ✅     |
| View Schedule      | ✅     |
| Admin Panel        | ❌     |

### Admin Access

| Feature            | Access |
| ------------------ | ------ |
| View Profile       | ✅     |
| View Courses       | ✅     |
| View Announcements | ✅     |
| View Grades        | ✅     |
| View Attendance    | ✅     |
| View Schedule      | ✅     |
| Add Students       | ✅     |
| Add Teachers       | ✅     |
| Add Courses        | ✅     |
| Delete Courses     | ✅     |
| Manage Users       | ✅     |
| View Statistics    | ✅     |

---

## Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB or full instance)

### Installation

1. Clone the repository
2. Update the connection string in `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=.;Database=StudentManagementDB;Trusted_Connection=True;MultipleActiveResultSets=true"
     }
   }
   ```
3. Run migrations:
   ```bash
   cd "Student Management Student"
   dotnet ef database update
   ```
4. Run the app:
   ```bash
   dotnet run
   ```

### Creating Users

1. Login as admin: `admin@example.com` / `Admin@123`
2. Navigate to **Admin Panel** → **Add Teacher** to create teacher accounts
3. Students can self-register at `/Account/Register`

---

## Default Credentials

| Role  | Email               | Password    |
| ----- | ------------------- | ----------- |
| Admin | `admin@example.com` | `Admin@123` |

> **Note:** Change these credentials in production!

---

## Key Files Reference

| File                                                                                | Purpose                                    |
| ----------------------------------------------------------------------------------- | ------------------------------------------ |
| [`Program.cs`](Student Management Student/Program.cs)                               | App startup, Identity config, role seeding |
| [`Appdatabase.cs`](Student Management Student/Database/Appdatabase.cs)              | DbContext with Identity + custom entities  |
| [`AppUser.cs`](Student Management Student/Entity/User/AppUser.cs)                   | Custom user model                          |
| [`Login.cshtml.cs`](Student Management Student/Pages/Account/Login.cshtml.cs)       | Login logic with role-based redirect       |
| [`Dashboard.cshtml`](Student Management Student/Pages/Dashboard.cshtml)             | Role-aware main dashboard                  |
| [`_MainLayout.cshtml`](Student Management Student/Pages/Shared/\_MainLayout.cshtml) | Layout with dynamic sidebar                |
| [`TeacherService.cs`](Student Management Student/Services/TeacherService.cs)        | Teacher-specific business logic            |
| [`AdminUserService.cs`](Student Management Student/Services/AdminUserService.cs)    | Admin user management logic                |
