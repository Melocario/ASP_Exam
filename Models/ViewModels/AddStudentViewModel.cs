using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace StudentAttendanceSystem.Models.ViewModels
{
    public class AddStudentViewModel
    {
        [Required]
        [MaxLength(100)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(20)]
        [Display(Name = "Student ID")]
        public string StudentNumber { get; set; } = string.Empty;
        
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;
        
        [Display(Name = "Assigned Group")]
        public int? GroupId { get; set; }
        
        [Display(Name = "Avatar")]
        public IFormFile? AvatarFile { get; set; }
    }
}