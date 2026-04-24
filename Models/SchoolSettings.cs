using System.ComponentModel.DataAnnotations;

namespace E_LEARNP.Models
{
    public class SchoolSettings
    {
        public int Id { get; set; }

        public int SchoolId { get; set; }
        public School School { get; set; }

        [Required]
        public string WhatsAppToken { get; set; }

        [Required]
        public string WhatsAppPhoneNumberId { get; set; }

        // Optional
        public string WhatsAppBusinessNumber { get; set; }
    }

}
