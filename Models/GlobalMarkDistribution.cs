using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace E_LEARNP.Models
{
    public class GlobalMarkDistribution
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Session { get; set; }   // e.g. "2024/2025"

        [Required]
        public string Term { get; set; }      // e.g. "First Term"

        // Max raw marks
        [Required]
        public int CbtMaxScore { get; set; } = 30;

        [Required]
        public int EssayMaxScore { get; set; } = 30;

        // Weights in percentage
        [Range(0, 100)]
        public int CbtWeight { get; set; } = 30;

        [Range(0, 100)]
        public int EssayWeight { get; set; } = 70;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;



    }
}
