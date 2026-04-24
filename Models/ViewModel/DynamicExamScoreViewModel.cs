using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models.ViewModel
{
    public class DynamicExamScoreViewModel
    {

        public string Subject { get; set; }
        public string Term { get; set; }
        public string Session { get; set; }
        public string ClassName { get; set; }

        public List<string> SelectedExamIds { get; set; } = new List<string>();
        public List<string> AllCATitles { get; set; } = new List<string>(); // NEW
        public List<StudentExamScores> Students { get; set; } = new List<StudentExamScores>();





    }
}
