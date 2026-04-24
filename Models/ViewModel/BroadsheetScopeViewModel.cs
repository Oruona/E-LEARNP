using System.Collections.Generic;

namespace E_LEARNP.Models.ViewModel
{
    public class BroadsheetScopeViewModel
    {
        public string Subject { get; set; }
        public string Term { get; set; }
        public string Session { get; set; }
        public string ClassName { get; set; }
        public List<string> Subjects { get; set; } = new List<string>(); // e.g., Calculus, Algebra, English

        public List<string> AllowedExamIds { get; set; } = new List<string>();
        public List<string> AllowedCATypes { get; set; } = new List<string>();
        public TermSessionWeightConfig WeightConfig { get; set; }
        public Dictionary<string, decimal> CBTWeights { get; set; } = new Dictionary<string, decimal>();
        public decimal TotalCBTWeight { get; set; }
        public decimal CAWeight { get; set; }

    }

}
