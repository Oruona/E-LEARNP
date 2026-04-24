using System.Collections.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
namespace E_LEARNP.Models
{
    public class EssayExam
    {


        public int Id { get; set; } // Primary Key
        public string ExamId { get; set; } // Business Key (unique string)
        public string Subject { get; set; }
        public string Class { get; set; }
        public string Session { get; set; }
        public string Term { get; set; }
        public string ExamType { get; set; }
        public string ExamSeries { get; set; }
        public int DurationMinutes { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public ICollection<EssayQuestion> EssayQuestions { get; set; }

    }
}
 