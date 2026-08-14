using CRUDWithRazorPages.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace Student_Management_Student.Pages.Student
{
    [Authorize]
    public class EditProfileModel : PageModel
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly App_database _db;

        public EditProfileModel(UserManager<AppUser> userManager, App_database db)
        {
            _userManager = userManager;
            _db = db;
        }

        public AppUser? CurrentUser { get; set; }
        public StudentManagementSystem.Models.Student? StudentRecord { get; set; }

        [BindProperty]
        public EditProfileInput Input { get; set; } = new();

        public string Message { get; set; } = "";

        public class EditProfileInput
        {
            [Display(Name = "First Name")]
            public string FirstName { get; set; } = string.Empty;

            [Display(Name = "Last Name")]
            public string LastName { get; set; } = string.Empty;

            [EmailAddress(ErrorMessage = "Invalid email address")]
            [Display(Name = "Email")]
            public string Email { get; set; } = string.Empty;

            [Display(Name = "Date of Birth")]
            [DataType(DataType.Date)]
            public DateTime DateOfBirth { get; set; }

            [Phone(ErrorMessage = "Invalid phone number")]
            [Display(Name = "Phone Number")]
            public string Phone { get; set; } = string.Empty;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            CurrentUser = await _userManager.GetUserAsync(User);
            if (CurrentUser == null)
                return RedirectToPage("/Account/Login");

            // Fetch Student record
            StudentRecord = await _db.Students
                .FirstOrDefaultAsync(s => s.Email == CurrentUser.Email);

            // Populate the form with current data
            Input.FirstName = CurrentUser.FirstName;
            Input.LastName = CurrentUser.LastName;
            Input.Email = CurrentUser.Email;
            Input.DateOfBirth = CurrentUser.DateOfBirth;
            Input.Phone = StudentRecord?.Phone ?? string.Empty;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            CurrentUser = await _userManager.GetUserAsync(User);
            if (CurrentUser == null)
                return RedirectToPage("/Account/Login");

            StudentRecord = await _db.Students
                .FirstOrDefaultAsync(s => s.Email == CurrentUser.Email);

            if (!ModelState.IsValid)
                return Page();

            try
            {
                // Update AppUser
                CurrentUser.FirstName = Input.FirstName;
                CurrentUser.LastName = Input.LastName;
                CurrentUser.DateOfBirth = Input.DateOfBirth;

                var userUpdateResult = await _userManager.UpdateAsync(CurrentUser);
                if (!userUpdateResult.Succeeded)
                {
                    Message = "Error updating user information";
                    return Page();
                }

                // Update or create Student record
                if (StudentRecord == null)
                {
                    StudentRecord = new StudentManagementSystem.Models.Student
                    {
                        Email = CurrentUser.Email,
                        FirstName = Input.FirstName,
                        LastName = Input.LastName,
                        DateOfBirth = Input.DateOfBirth,
                        Phone = Input.Phone,
                        StudentNumber = GenerateStudentNumber(),
                        EnrollmentDate = DateTime.UtcNow,
                        IsActive = true
                    };
                    _db.Students.Add(StudentRecord);
                }
                else
                {
                    StudentRecord.FirstName = Input.FirstName;
                    StudentRecord.LastName = Input.LastName;
                    StudentRecord.DateOfBirth = Input.DateOfBirth;
                    StudentRecord.Phone = Input.Phone;
                    _db.Students.Update(StudentRecord);
                }

                await _db.SaveChangesAsync();
                Message = "✅ Profile updated successfully!";
                return RedirectToPage("/Student/Profile");
            }
            catch (Exception ex)
            {
                Message = $"Error: {ex.Message}";
                return Page();
            }
        }

        private string GenerateStudentNumber()
        {
            return $"STU{DateTime.UtcNow.Ticks % 1000000}";
        }
    }
}
