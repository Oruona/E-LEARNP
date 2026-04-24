using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace E_LEARNP.Models
{
    public class Register_Student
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

        public string? Class { get; set; }

        [Display(Name = "Gender")]
        public string? Gender { get; set; }

        [Required(ErrorMessage = "Department is required.")]
        [MaxLength(20)]
        public string? Department { get; set; }

        [Required(ErrorMessage = " Subject is required.")]
        [MaxLength(25)]
        public string? Subject { get; set; }

        public byte[]? Image { get; set; }
        public string? Session { get; set; }
        public string? Term { get; set; }
        [Required]
            public DateTime Date { get; set; }
        // Auth
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string FullName => $"{LastName} {FirstMidName}";
        
        public string BaseClass { get; set; }   // e.g. "JSS2"
        public string ArmTag { get; set; }      // e.g. "Ruby2"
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

        // Many-to-many navigation property
        public ICollection<Form> StudentForms { get; set; } = new List<Form>();
        public ICollection<Score> Scores { get; set; } = new List<Score>();
        public ICollection<ExamAttempt> Attempts { get; set; } = new List<ExamAttempt>();
        public ICollection<StudentPhone> PhoneNumbers { get; set; } = new List<StudentPhone>();
        public int? SchoolId { get; set; }
        public School? School { get; set; }


    }

}
