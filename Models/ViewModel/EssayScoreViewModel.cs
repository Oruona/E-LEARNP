using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models.ViewModel
{
    public class EssayScoreViewModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public decimal CBTScore { get; set; }
        public decimal UpdatedCBTScore { get; set; }

    }
}
