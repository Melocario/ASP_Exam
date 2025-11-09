using System.ComponentModel.DataAnnotations;

namespace StudentAttendanceSystem.Models
{
    // Attendance Session (e.g., Morning session 8:30-9:50)
    public class AttendanceSession
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty; // e.g., "Morning Session"
        
        [Required]
        public TimeSpan StartTime { get; set; }
        
        [Required]
        public TimeSpan EndTime { get; set; }
        
        [Required]
        public DateTime Date { get; set; }
        
        public int GroupId { get; set; } // Foreign key to Group
        public Group Group { get; set; } = null!; // Navigation property
        
        public int? TeacherId { get; set; } // Foreign key to Teacher (who created the session)
        public Teacher? Teacher { get; set; } // Navigation property
        
        public int? SubjectId { get; set; } // Foreign key to Subject
        public Subject? Subject { get; set; } // Navigation property
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public virtual ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();
    }
}