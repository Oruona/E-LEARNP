using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models.ViewModel
{
    public class QuestionVm
    {
        public int Id { get; set; }
        public string QuestionHtml { get; set; }
        public List<string> Options { get; set; } = new List<string>(); // already split by '☀'
    }
}
