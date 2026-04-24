using System.ComponentModel.DataAnnotations;

namespace E_LEARNP.Models
{
    public class SCHsettings
    {
        public int Id { get; set; }

        public int SCHId { get; set; }
        public SCH School { get; set; }

        [Required]
        public string WhatsAppToken { get; set; }

        [Required]
        public string WhatsAppPhoneNumberId { get; set; }

        // Optional
        public string WhatsAppBusinessNumber { get; set; }

    }
}
