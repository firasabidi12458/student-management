namespace StudentManagementSystem.Models
{
    public class Student
    {
        public int Id { get; set; }

        public string StudentNumber { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string Phone { get; set; }

        public DateTime EnrollmentDate { get; set; }

        public bool IsActive { get; set; }
    }
}