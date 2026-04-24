using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models
{
    public class StudentFormHistory
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public Register_Student Student { get; set; }

        public int FormId { get; set; }
        public Form Form { get; set; }

        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; } // null = still active
        public string Session { get; set; }    // e.g. "2025/2026"



    }
}
