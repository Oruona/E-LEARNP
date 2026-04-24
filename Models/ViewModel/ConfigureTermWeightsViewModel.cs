using System.Collections.Generic;
using System.Linq;
namespace E_LEARNP.Models.ViewModel
{
    public class ConfigureTermWeightsViewModel
    {
        public int TermId { get; set; }
        public string TermName { get; set; }
        public string SessionName { get; set; }
        public List<CBTWeightConfigViewModel> Items { get; set; } = new List<CBTWeightConfigViewModel>();

        public decimal TotalCBTWeight => Items?.Sum(i => i.Weight) ?? 0m;
        public decimal CAWeight => 1.0m - TotalCBTWeight;


    }
}
