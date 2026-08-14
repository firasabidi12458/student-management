# User Models Folder Architecture

This folder contains all domain models for the Student Management System. Models are organized into logical subfolders based on their domain responsibilities.

## Folder Structure

```
user/
├── User/                    # Identity and User-related models
│   ├── AppUser.cs          # Base application user (extends IdentityUser)
│   └── Student.cs          # Student profile information
│
├── Academic/               # Academic domain models
│   ├── Course.cs           # Course offerings
│   ├── StudentCourse.cs    # Student enrollment junction table
│   ├── Grade.cs            # Assessment grades and scores
│   ├── Attendance.cs       # Attendance records
│   ├── Announcement.cs     # Announcements and notifications
│   └── ClassSchedule.cs    # Class timetable entries
│
└── README.md              # This documentation file
```

## Model Descriptions

### User Folder
Contains identity and user-related models for authentication and user profile management.

#### AppUser.cs
- **Purpose**: Primary authentication user model extending ASP.NET Core Identity
- **Key Properties**: FirstName, LastName, DateOfBirth, IsActive, CreatedAt
- **Relationships**: 1-to-Many with StudentCourse, Grade, Attendance, Announcement
- **Usage**: Used throughout the system for identity, authorization, and audit trails

#### Student.cs
- **Purpose**: Legacy student profile model representing student-specific information
- **Key Properties**: StudentNumber, FirstName, LastName, Email, Phone, EnrollmentDate
- **Note**: Distinct from AppUser; maintains separate profile data
- **Usage**: Used in Pages\Student\Profile.cshtml.cs and Pages\Student\EditProfile.cshtml.cs

### Academic Folder
Contains all academic domain models related to courses, grades, attendance, and scheduling.

#### Course.cs
- **Purpose**: Represents a course offering
- **Key Properties**: Code, Name, Credits, Instructor, Room, Status, Capacity, EnrolledCount
- **Relationships**: 1-to-Many with StudentCourse, Grade, Attendance, Announcement, ClassSchedule
- **Usage**: Referenced by student enrollment, grading, and scheduling pages

#### StudentCourse.cs
- **Purpose**: Junction table linking Students to Courses (enrollment)
- **Key Properties**: StudentId, CourseId, EnrollmentDate, Grade, GradePoints
- **Relationships**: Many-to-One with AppUser (Student) and Course
- **Usage**: Tracks student enrollments and final course grades

#### Grade.cs
- **Purpose**: Records individual assessment scores for a student in a course
- **Key Properties**: StudentId, CourseId, Score, MaxScore, AssessmentType, AssessmentName
- **Assessment Types**: Quiz, Assignment, Exam, Lab, Project
- **Relationships**: Many-to-One with AppUser (Student) and Course
- **Usage**: Grades page displays detailed assessment breakdown

#### Attendance.cs
- **Purpose**: Tracks student attendance in courses
- **Key Properties**: StudentId, CourseId, Date, Status, Remarks
- **Status Values**: Present, Absent, Late, Excused
- **Relationships**: Many-to-One with AppUser (Student) and Course
- **Usage**: Attendance tracking and reporting

#### Announcement.cs
- **Purpose**: System announcements and notifications for students
- **Key Properties**: Title, Content, AuthorId, Category, PublishedAt, CourseId
- **Categories**: General, Academic, Event, Urgent
- **Scope**: Can be general (null CourseId) or course-specific
- **Relationships**: Many-to-One with Course (optional)
- **Usage**: News and updates displayed to students

#### ClassSchedule.cs
- **Purpose**: Course timetable entries specifying when and where classes meet
- **Key Properties**: CourseId, DayOfWeek, StartTime, EndTime, Room, Building
- **Days Supported**: Monday through Sunday
- **Relationships**: Many-to-One with Course
- **Usage**: Schedule page displays class timetable

## Namespace

All models use the namespace: **StudentManagementSystem.Models**

This ensures consistent imports across the entire application:
```csharp
using StudentManagementSystem.Models;
```

## Entity Relationships

```
AppUser (Identity Core)
├── StudentCourse (1:N) → Links to Courses
├── Grade (1:N)
├── Attendance (1:N)
└── Announcement (1:N) - As Author

Course
├── StudentCourse (1:N) → Links to Students
├── Grade (1:N)
├── Attendance (1:N)
├── Announcement (1:N) - Course-specific
└── ClassSchedule (1:N)
```

## Database Mapping

All models are mapped to the database through Entity Framework Core in `Database/Appdatabase.cs`:

```csharp
public virtual DbSet<Student> Students { get; set; }
public virtual DbSet<Course> Courses { get; set; }
public virtual DbSet<StudentCourse> StudentCourses { get; set; }
public virtual DbSet<Grade> Grades { get; set; }
public virtual DbSet<Attendance> Attendances { get; set; }
public virtual DbSet<Announcement> Announcements { get; set; }
public virtual DbSet<ClassSchedule> ClassSchedules { get; set; }
```

## Design Patterns

### XML Documentation
All properties are documented with XML comments for IntelliSense support and API documentation generation.

### Navigation Properties
All models include virtual navigation properties for Entity Framework relationship loading:
```csharp
public virtual AppUser? Student { get; set; }
public virtual Course? Course { get; set; }
```

### Nullable Reference Types
Models use nullable reference types (string?, Course?) following C# best practices.

### String Defaults
String properties default to `string.Empty` instead of null for better null safety:
```csharp
public string Code { get; set; } = string.Empty;
```

## Adding New Models

When adding new models to this folder:

1. **Determine Domain**: Place in User/ or Academic/ subfolder based on responsibility
2. **Use Consistent Namespace**: Always use `StudentManagementSystem.Models`
3. **Add XML Documentation**: Document all public properties and classes
4. **Include Navigation Properties**: Add virtual properties for EF Core relationships
5. **Update Appdatabase.cs**: Add DbSet<YourModel> to App_database context
6. **Create Migrations**: Run `Add-Migration` to generate database migration

Example:
```csharp
namespace StudentManagementSystem.Models
{
	/// <summary>
	/// Represents [what this model does]
	/// </summary>
	public class MyNewModel
	{
		/// <summary>
		/// Unique identifier
		/// </summary>
		public int Id { get; set; }

		// Additional properties...
	}
}
```

## Migration History

Database migrations are stored in the `Migrations/` folder and include:
- Initial Identity setup
- Academic models (Courses, Grades, Attendance)
- Class schedules

## Best Practices

- ✅ Keep models focused on domain representation (avoid business logic)
- ✅ Use foreign key properties and navigation properties consistently
- ✅ Document complex properties with XML comments
- ✅ Maintain the namespace hierarchy for clarity
- ✅ Use nullable reference types for optional properties
- ❌ Avoid direct DbContext access in models
- ❌ Don't duplicate logic between similar models

## Related Documentation

- Database Context: `Database/Appdatabase.cs`
- Page Models: `Pages/Student/` and `Pages/Account/`
- Configuration: `Program.cs` (Identity setup)
