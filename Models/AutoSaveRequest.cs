using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models
{
    public class AutoSaveRequest
    {
        public int AttemptId { get; set; }
        public string AnswersJson { get; set; }
    }
}
