using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models
{
    public class Examination
    {
        public int ExaminationID { get; set; }
        public string? ExamId { get; set; }
        public virtual ICollection<SCHDU>? SCHDUS { get; set; }
    }
}
