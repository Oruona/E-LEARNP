using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace E_LEARNP.Models
{
    public class School
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; }

        [MaxLength(250)]
        public string Address { get; set; }

        [MaxLength(100)]
        public string City { get; set; }

        [MaxLength(100)]
        public string State { get; set; }

        [MaxLength(20)]
        public string Phone { get; set; }

        [MaxLength(100)]
        public string Email { get; set; }
        
        // Optional branding
        public byte[] Logo { get; set; }

        // Navigation
        public ICollection<Register_Student> Students { get; set; } = new List<Register_Student>();
        public SchoolSettings Settings { get; set; }
    }

}
