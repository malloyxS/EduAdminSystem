#nullable disable
namespace EduAdminSystem.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; } // Admin, Teacher, Director

        public User()
        {
            Login = "";
            PasswordHash = "";
            Role = "Guest";
        }
    }
}