using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models
{
    public class ScoreDetail
    {
        public decimal? CBTScore { get; set; }
        public Dictionary<string, decimal?> CAScores { get; set; }

        public decimal ComputeFinal(decimal cbtWeight, decimal caWeight)
        {
            decimal examScore = CBTScore ?? 0;
            decimal totalCAScore = CAScores?.Values.Where(v => v.HasValue).Sum(v => v.Value) ?? 0;

            return (examScore * cbtWeight) + (totalCAScore * caWeight);
        }
    }

}
