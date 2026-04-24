using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace E_LEARNP.Models
{
    public class stut
    {

        public int Id { get; set; }



        public string? Name { get; set; }

        public string? Class { get; set; }
        public string? Department { get; set; }
        public string? Subject { get; set; }
        [Required]
        public string? Score { get; set; }

        public string? ExamtypeD { get; set; }
        public string? Session { get; set; }
        public string? Term { get; set; }








    }
}
