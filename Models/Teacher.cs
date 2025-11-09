using System.ComponentModel.DataAnnotations;

namespace StudentAttendanceSystem.Models
{
    // Teacher-specific information
    public class Teacher
    {
        public int Id { get; set; }
        
        [Required]
        public string UserId { get; set; } = string.Empty; // Foreign key to ApplicationUser
        
        public ApplicationUser User { get; set; } = null!; // Navigation property
        
        [MaxLength(500)]
        public string? Specialization { get; set; }
        
        [MaxLength(1000)]
        public string? Bio { get; set; }
        
        public DateTime HireDate { get; set; } = DateTime.Now;
        
        // Navigation properties
        public virtual ICollection<Group> Groups { get; set; } = new List<Group>();
        public virtual ICollection<AttendanceSession> AttendanceSessions { get; set; } = new List<AttendanceSession>();
    }
}
