namespace EduAdminSystem.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Surname { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string? Patronymic { get; set; }
        public DateTime BirthDate { get; set; }
        public string? Phone { get; set; }
        public int GroupId { get; set; }
        public Group Group { get; set; } = null!;
    }
}