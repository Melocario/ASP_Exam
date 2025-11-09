using System.ComponentModel.DataAnnotations;

namespace StudentAttendanceSystem.Models.ViewModels
{
    public class AddGroupViewModel
    {
        [MaxLength(100)]
        [Display(Name = "Group Name")]
        public string Name { get; set; } = string.Empty;
        
        // Alternative field name for compatibility
        [MaxLength(100)]
        public string? GroupName { get; set; }
        
        [MaxLength(50)]
        public string? GroupCode { get; set; }
        
        [MaxLength(500)]
        [Display(Name = "Description")]
        public string? Description { get; set; }
        
        public DateTime? StartDate { get; set; }
        
        public DateTime? EndDate { get; set; }
        
        [Display(Name = "Assigned Teacher")]
        public int? TeacherId { get; set; }
        
        [Range(1, 100)]
        public int? MaxStudents { get; set; }
    }
}