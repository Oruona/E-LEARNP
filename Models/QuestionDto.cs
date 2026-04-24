using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models
{
    public class QuestionDto
    {

        public int Id { get; set; }

        // Question text (stored as HTML in DB)
        public string Question { get; set; }

        // List of options (split by your ☀ delimiter in ScheduleQuestion)
        public List<string> Options { get; set; } = new List<string>();
    }
}
