using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace E_LEARNP.Models
{
    public class ScheduledQuestion
    {
        [Key]
        public int Id { get; set; }

        public int? QuestionId { get; set; } // Optional link to original
        public string ExamId { get; set; }   // Foreign key
                public string Question { get; set; }
        public string Options { get; set; }  // ☀-delimited
        public string Answer { get; set; }

        // Navigation: many questions → 1 exam
        public Exam Exam { get; set; }
        

        //public int StudentId { get; set; }
        //public Register_Student Student { get; set; }





    }
}
