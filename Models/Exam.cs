using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace E_LEARNP.Models
{
    public class Exam
    {
        [Key]
        
        public string ExamId { get; set; }   // e.g. "MTH101-2025"

       
        public string Subject { get; set; }

       
        public string Class { get; set; }

    
        public string Session { get; set; }   // e.g. "2024/2025"


        //public int TermId { get; set; }      // e.g. "First Term"
        public string Term { get; set; }

        public string ExamType { get; set; }  // e.g. "Midterm" or "Final"

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }
        public string Teacher { get; set; }
        [Required]
        public TimeSpan StartTime { get; set; }
        [Required]
        public int DurationInMinutes { get; set; }  // ✅ individual student’s countdown
        [Required]
        public bool IsFinalized { get; set; } = true;
        ////[Display(Name = "MarksPerQuestion")]

        //public Double MarksPerQ { get; set; }
        public ICollection<ScheduledQuestion> ScheduledQuestions { get; set; } = new List<ScheduledQuestion>();
        public ICollection<ExamAttempt> ExamAttempts { get; set; } = new List<ExamAttempt>();

    }



}

