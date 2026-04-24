using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace E_LEARNP.Models
{
    public class SCHDU
    {
        public int SCHDUID { get; set; }

        public string? Subject { get; set; }
        public string? Class { get; set; }
        public int? QuestnID { get; set; }
        public string? Questn { get; set; }
        public string? Answer { get; set; }
        public string? Options { get; set; }
        [Display(Name = "Examtype")]
        public string? ExamType { get; set; }
        [Display(Name = "Exam Title")]
        public string? Exam_Title { get; set; }
        public DateTime? Startdate { get; set; }
        public DateTime? Enddate { get; set; }
        public string? Term { get; set; }
        public string? Session { get; set; }
        public string? School { get; set; }
        public int? ExaminationID { get; set; }
        public string? Teacher { get; set; }
        public  Examination? Examination { get; set; }

    }
}
