using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using E_LEARNP.helpers;

namespace E_LEARNP.Models.ViewModel
{
    public class StudentScoreRow
    {
        public string Name { get; set; }
        public Dictionary<string, int?> SubjectScores { get; set; }

        public int TotalScore => SubjectScores.Values.Where(v => v.HasValue).Sum(v => v.Value);
        public double AverageScore => SubjectScores.Values.Where(v => v.HasValue).DefaultIfEmpty(0).Average(v => v.Value);



    }
}
