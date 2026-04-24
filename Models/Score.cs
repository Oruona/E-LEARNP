using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace E_LEARNP.Models
{
    using E_LEARNP.Models.ViewModel;
    public class Score
    {

        public int Id { get; set; }

        public int StudentId { get; set; }       // FK -> Register_Student
        public Register_Student Student { get; set; }
        public string ExamId { get; set; }       // FK -> Exam (string)
        public Exam Exam { get; set; }
        public string TotalQuestions { get; set; }
        public decimal Percentage { get; set; }  
        public string Subject { get; set; }
        public string Term { get; set; }   
        public int CorrectAnswers { get; set; }
        public int AttemptId { get; set; }
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
       public string Session { get;set; }
        public decimal EssayScore { get; set; }    // Entered by teacher
        public decimal UpdatedCBTScore { get; set; } // CBT + Essay
        public string ClassName { get; set; }
        public string ExamType { get; set; }
        public decimal FinalScore { get; set; }
        public bool IsSubmittedToAdmin { get; set; } = false;

        //public ICollection<CAScore> CAs { get; set; } = new List<CAScore>();


    }
}

