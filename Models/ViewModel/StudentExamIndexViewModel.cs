using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models.ViewModel
{
    public class StudentExamIndexViewModel
    {
        public string FullName { get; set; }
        public string Class { get; set; }

        public IEnumerable<Exam> Exams { get; set; } = new List<Exam>();
        public IEnumerable<ExamAttempt> ActiveAttempts { get; set; } = new List<ExamAttempt>();


    }
}
