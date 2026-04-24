using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace E_LEARNP.helpers
{
    public class SubjectScoreDetail
    {
        // Holds CBT+Essay scores keyed by exam type (e.g. "ISTTEST", "MIDTERM", "EXAM")
        public Dictionary<string, decimal?> CBTScoreMap { get; set; } = new Dictionary<string, decimal?>();

        // Holds CA scores keyed by CA type (e.g. "CA1", "Project", "Quiz")
        public Dictionary<string, decimal?> CAScores { get; set; } = new Dictionary<string, decimal?>();

        public decimal FinalScore { get; set; }
        public bool IsApprovedByAdmin { get; set; }

        // ✅ Computes the final score using CBT weights and CA remainder
        public decimal ComputeFinal(Dictionary<string, decimal> cbtWeights)
        {
            decimal cbtTotal = 0;

            // Apply weights as percentages of CBT+Essay scores
            foreach (var kvp in CBTScoreMap)
            {
                if (kvp.Value.HasValue && cbtWeights.ContainsKey(kvp.Key.ToUpper()))
                {
                    // weight is e.g. 0.3 → 30%
                    cbtTotal += kvp.Value.Value * cbtWeights[kvp.Key.ToUpper()];
                }
            }

            // Average CA scores
            var approvedCAs = CAScores
                .Where(c => c.Value.HasValue)
                .Select(c => c.Value.Value)
                .ToList();

            decimal caTotal = 0;
            if (approvedCAs.Count > 0)
            {
                decimal caAverage = approvedCAs.Average();
                decimal caWeight = 1 - cbtWeights.Values.Sum(); // remainder goes to CA
                caTotal = caAverage * caWeight;
            }

            // Final score = weighted CBTs + weighted CA average
            return cbtTotal + caTotal;
        }
    }


}

