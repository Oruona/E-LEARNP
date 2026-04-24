using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models.ViewModel
{
    public class ContinuousAssessment
    {
        public int Id { get; set; }
        public int ScoreId { get; set; }
        public string Title { get; set; } // e.g. "CA1", "Quiz", "Project"
        public decimal Score { get; set; }

        public Score ScoreRecord{ get; set; }
    }
}
