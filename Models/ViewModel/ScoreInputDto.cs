using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models
{
    public class ScoreInputDto
    {

        public string ExamId { get; set; }                 // The exam being scored
        public int StudentId { get; set; }                 // The student receiving the score

        public int CBTScore { get; set; }              // Score from CBT exam
        public decimal EssayScore { get; set; }            // Score from essay section

        public Dictionary<string, decimal> CAScores { get; set; } = new Dictionary<string, decimal>();


        public decimal FinalScore { get; set; }            // Computed total score
    }
}
