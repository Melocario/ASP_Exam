using System.ComponentModel.DataAnnotations;

namespace StudentAttendanceSystem.Models
{
    // Student-specific information
    public class Student
    {
        public int Id { get; set; }
        
        [Required]
        public string UserId { get; set; } = string.Empty; // Foreign key to ApplicationUser
        
        public ApplicationUser User { get; set; } = null!; // Navigation property
        
        [Required]
        [MaxLength(20)]
        public string StudentNumber { get; set; } = string.Empty;
        
        [MaxLength(255)]
        public string? ProfilePicture { get; set; } // Stores the exact filename of the profile picture
        
        public int? GroupId { get; set; } // Foreign key to Group
        public Group? Group { get; set; } // Navigation property
        
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;
        
        // Navigation properties
        public virtual ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();
    }
}