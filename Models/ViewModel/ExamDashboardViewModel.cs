using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models.ViewModel
{
    public class ExamDashboardViewModel
    {
        public string Term { get; set; }
        public string Session { get; set; }
        public string Subject { get; set; }
        public string ClassName { get; set; }
        public List<string> ExamIds { get; set; } = new List<string>();


    }
}
