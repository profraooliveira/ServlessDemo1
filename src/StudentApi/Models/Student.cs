using System;
using System.ComponentModel.DataAnnotations;

namespace StudentApi.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Course { get; set; }
        
        [Range(16, 100)]
        public int Age { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        public bool IsActive { get; set; } = true;
    }

    public class CreateStudentDto
    {
        [Required]
        public string Name { get; set; }
        
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        [Required]
        public string Course { get; set; }
        
        [Range(16, 100)]
        public int Age { get; set; }
    }

    public class UpdateStudentDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Course { get; set; }
        public int? Age { get; set; }
    }
}