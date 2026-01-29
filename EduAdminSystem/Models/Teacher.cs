using System.Collections.Generic;

namespace EduAdminSystem.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public string Surname { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string? Patronymic { get; set; }
        public string Specialization { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public int? UserId { get; set; }
        public User? User { get; set; }
        public List<Group>? Groups { get; set; } = new List<Group>();
        public string FullName => $"{Surname} {FirstName} {Patronymic ?? ""}".Trim();
    }
}