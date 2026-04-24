using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models.ViewModel
{
    public class StudentExamScores
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }

        public Dictionary<string, decimal?> UpdatedCBTScores { get; set; } = new Dictionary<string, decimal?>(); // ExamId → Score
        public Dictionary<string, decimal?> CAs { get; set; } = new Dictionary<string, decimal?>(); // CA Title → Score
                                                                                                    // ✅ Computed values for broadsheet
        public decimal CBTSubtotal { get; set; }       // Weighted CBT subtotal
        public decimal CAContribution { get; set; }    // Weighted CA contribution
        public decimal FinalScore { get; set; }        // Final score = CBTSubtotal + CAContribution

        // ✅ Status flag
        public bool IsSubmitted { get; set; }          // True if scores submitted to admin
    }


    }

