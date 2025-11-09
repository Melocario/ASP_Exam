using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace StudentAttendanceSystem.Models.ViewModels
{
    public class AddTeacherViewModel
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
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;
        
        [MaxLength(500)]
        [Display(Name = "Specialization")]
        public string? Specialization { get; set; }
        
        [MaxLength(1000)]
        [Display(Name = "Bio")]
        public string? Bio { get; set; }
        
        [Display(Name = "Avatar")]
        public IFormFile? AvatarFile { get; set; }
    }
}