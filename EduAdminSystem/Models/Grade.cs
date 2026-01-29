namespace EduAdminSystem.Models
{
    public class Grade
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int? Value { get; set; }
        public bool IsPresent { get; set; }
        public string? Comment { get; set; }
        public int ScheduleId { get; set; }
        public Schedule Schedule { get; set; } = null!; // или = new Schedule();
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!; // или = new Student();
    }
}