using System.Collections.Generic;

namespace EduAdminSystem.Models
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Direction { get; set; }
        public int? TeacherId { get; set; }
        public Teacher? Teacher { get; set; }
        public List<Student>? Students { get; set; } = new List<Student>();
    }
}