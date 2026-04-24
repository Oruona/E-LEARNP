using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models.ViewModel
{
    public class StudentExamViewModel
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public string Class { get; set; }
        public string Username { get; set; }
        public string PhotoUrl { get; set; }
        public List<Exam> Exams { get; set; } = new List<Exam>();
    }
}
