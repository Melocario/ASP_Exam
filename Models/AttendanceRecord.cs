using System.ComponentModel.DataAnnotations;

namespace StudentAttendanceSystem.Models
{
    // Individual attendance record for a student in a session
    public class AttendanceRecord
    {
        public int Id { get; set; }
        
        public int StudentId { get; set; } // Foreign key to Student
        public Student Student { get; set; } = null!; // Navigation property
        
        public int AttendanceSessionId { get; set; } // Foreign key to AttendanceSession
        public AttendanceSession AttendanceSession { get; set; } = null!; // Navigation property
        
        public AttendanceStatus Status { get; set; } = AttendanceStatus.Absent;
        
        public DateTime? CheckInTime { get; set; }
        
        [MaxLength(500)]
        public string? Notes { get; set; }
        
        public DateTime RecordedAt { get; set; } = DateTime.Now;
        
        [Required]
        public string RecordedById { get; set; } = string.Empty; // Who recorded this (Teacher/Admin)
        public ApplicationUser RecordedBy { get; set; } = null!; // Navigation property
    }
    
    public enum AttendanceStatus
    {
        Present = 1,
        Absent = 2,
        Late = 3,
        Excused = 4
    }
}