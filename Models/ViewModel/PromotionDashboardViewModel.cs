using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models.ViewModel
{
    public class PromotionDashboardViewModel
    {
        public string Session { get; set; }
        public List<FormSummary> Forms { get; set; } = new List<FormSummary>();
    }
}
