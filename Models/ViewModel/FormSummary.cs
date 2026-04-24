using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models.ViewModel
{
    public class FormSummary
    {
        public string FormName { get; set; }
        public string BaseClass { get; set; }
        public string Tag { get; set; }
        public List<StudentSummary> Students { get; set; } = new List<StudentSummary>();



    }


}
