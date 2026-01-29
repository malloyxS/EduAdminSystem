using EduAdminSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EduAdminSystem.Models
{
    public class Schedule
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Subject { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Room { get; set; } = string.Empty;

        [Range(1, 7)]
        public int DayOfWeek { get; set; }

        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Planned";

        public int TeacherId { get; set; }
        public int GroupId { get; set; }

        public virtual Teacher? Teacher { get; set; }
        public virtual Group? Group { get; set; }
        public virtual ICollection<Grade>? Grades { get; set; }
    }
}