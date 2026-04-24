using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models
{
    public class DeleteQuestionRequest
    {
        public string ExamId { get; set; }
        public int QuestionId { get; set; }
    }
}
