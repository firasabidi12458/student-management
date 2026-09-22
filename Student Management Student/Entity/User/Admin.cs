using Microsoft.Identity.Client;

namespace Student_Management_Student.Entity.User
{
    public class Admin
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string Role { get; set; } = "Admin";


      

        






    }
}
