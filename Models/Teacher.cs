using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace E_LEARNP.Models
{
    public class Teacher
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "Last name is required.")]
        [Display(Name = "Last Name")]
        [MaxLength(50)]
        public string? LastName { get; set; }

        [Required(ErrorMessage = " FirstMidName is required.")]
        [Display(Name = " FirstMidName")]
        [MaxLength(50)]
        public string? FirstMidName { get; set; }

        [Required(ErrorMessage = "Gender is  required")]
        [MaxLength(20)]

        [Display(Name = "Gender")]
        public string? Gender { get; set; }

        [Required(ErrorMessage = "Department is required.")]
        [MaxLength(20)]
        public string? Department { get; set; }
        public byte[]? Image { get; set; }
        public string? Session { get; set; }
        public string? Term { get; set; }
        public DateTime Date { get; set; }
        // 📱 NEW PHONE FIELD
        [Phone(ErrorMessage = "Invalid phone number.")]
        [Display(Name = "Phone Number")]
        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        // 📧 NEW EMAIL FIELD
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        [Display(Name = "Email Address")]
        [MaxLength(100)]
        public string? Email { get; set; }
        // Auth
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string FullName => $"{LastName} {FirstMidName}";
        // 🏫 Multi-school awareness
        public int SchoolId { get; set; }
        public School School { get; set; }
    }
}
