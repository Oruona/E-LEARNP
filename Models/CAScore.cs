using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace E_LEARNP.Models
{
    public class CAScore
    {
        public int Id { get; set; } // Primary key

        public int StudentId { get; set; }
        public Register_Student Student { get; set; } // Navigation property
           
        public string Subject { get; set; } // e.g. "Mathematics"
        public string Term { get; set; } // e.g. "ISTTERM"
        public string Session { get; set; } // e.g. "2025-2026"
        public string ClassName { get; set; } // e.g. "SS1"

        public string CATitle { get; set; } // e.g. "CA1", "CA2", "Project"
        [Range(0, 20)]
        public decimal Score { get; set; }
        public bool SubmittedToAdmin { get; set; } = false;



    }
}
