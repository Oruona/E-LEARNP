using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace E_LEARNP.Models
{
    public class ExamAj
    {
        public class Exam
        {
            [Key]
            public string ExamId { get; set; }

            public string Subject { get; set; }
            public string Class { get; set; }
            public string Session { get; set; }
            public string Term { get; set; }

            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public TimeSpan StartTime { get; set; }     // ⏰ New: Exam begins at 10:00 AM, for example
            public int DurationInMinutes { get; set; }
            public string Teacher { get; set; }
            public bool IsFinalized { get; set; }

        }
    }
}