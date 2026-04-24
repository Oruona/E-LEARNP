using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace E_LEARNP.Models
{
    public class Select
    {
        [Key]
        public string ExamId { get; set; }

        public string Subject { get; set; }
        public string Class { get; set; }
        public string Session { get; set; }
        public string Term { get; set; }
        public string ExamType { get; set; }



    }
}
