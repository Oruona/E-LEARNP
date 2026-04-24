using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using E_LEARNP.helpers;

namespace E_LEARNP.Models.ViewModel
{
    public class BroadsheetRowViewModel
    {
        public string StudentName { get; set; }
        public int StudentId { get; set; }

        // Dictionary of subject scores (CBT/CA)
        public Dictionary<string, decimal?> SubjectScores { get; set; } = new Dictionary<string, decimal?>();

        // Computed totals
        public decimal TotalScore =>
            SubjectScores.Values.Where(v => v.HasValue).Sum(v => v.Value);

        public decimal AverageScore =>
            SubjectScores.Values.Where(v => v.HasValue).Select(v => v.Value).DefaultIfEmpty(0).Average();

        public int Rank { get; set; }

        public SubjectScoreDetail ScoreDetail { get; set; } = new SubjectScoreDetail();


      



        // 🔒 New property to indicate lock status
        public bool IsLocked { get; set; }
    }
}
