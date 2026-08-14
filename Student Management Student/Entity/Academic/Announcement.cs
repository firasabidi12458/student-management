namespace StudentManagementSystem.Models
{
    
    public class Announcement
    {
       
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public string AuthorId { get; set; } = string.Empty;

        public string AuthorName { get; set; } = string.Empty;

        public DateTime PublishedAt { get; set; }

        
        public string Category { get; set; } = "General";

        
        public bool IsActive { get; set; } = true;

    
        public int? CourseId { get; set; }

        
        public virtual Course? Course { get; set; }
    }
}
