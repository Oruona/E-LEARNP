using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace E_LEARNP.Models
{
    public class ExamAttempt
    {
        [Key]
        public int AttemptId { get; set; }

        [Required]
        public string ExamId { get; set; }
        public Exam Exam { get; set; }
        [Required]
        
        public int StudentId { get; set; }  // ✅ linked to Register_Student
        public Register_Student Student { get; set; }
        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        public string SavedAnswersJson { get; set; } = "{}";

        public bool IsCompleted { get; set; }
        public bool DriftApplied { get; set; } = false;


    }
}
