using System.ComponentModel.DataAnnotations;

namespace E_LEARNP.Models
{
    public class SubJect
    {
        [Key] // Explicitly marks this as the primary key
        public int SubJectId { get; set; }
        
        public string Subject { get; set; } 



    }
}
