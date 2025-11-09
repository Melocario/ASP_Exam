using System.ComponentModel.DataAnnotations;

namespace StudentAttendanceSystem.Models.ViewModels
{
    public class AddSubjectViewModel
    {
        [Required]
        [MaxLength(100)]
        [Display(Name = "Subject Name")]
        public string Name { get; set; } = string.Empty;
        
        [MaxLength(20)]
        [Display(Name = "Subject Code")]
        public string? Code { get; set; }
        
        [MaxLength(500)]
        [Display(Name = "Description")]
        public string? Description { get; set; }
        
        [Display(Name = "Assigned Teacher")]
        public int? TeacherId { get; set; }
    }
}