using System.Collections.Generic;

namespace E_LEARNP.Models.ViewModel
{
    public class WeightDashboardViewModel
    {
        public List<TermSessionWeightConfig> Configs { get; set; } = new List<TermSessionWeightConfig>();
        public TermSessionWeightConfig NewConfig { get; set; } = new TermSessionWeightConfig();
    }

}
