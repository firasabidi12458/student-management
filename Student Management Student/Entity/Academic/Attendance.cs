namespace StudentManagementSystem.Models
{
   
    public class Attendance
    {
        
        public int Id { get; set; }

        
        public string StudentId { get; set; } = string.Empty;

       
        public int CourseId { get; set; }

       
        public DateTime Date { get; set; }

        
        public string Status { get; set; } = string.Empty;

      
        public string? Remarks { get; set; }

        
        public virtual AppUser? Student { get; set; }

        
        public virtual Course? Course { get; set; }
    }
}
