using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models.ViewModel
{
    public class CBTConfigViewModel
    {

        public int TermId { get; set; }
        public List<CBTComponentViewModel> Components { get; set; } = new List<CBTComponentViewModel>();
    }
}
