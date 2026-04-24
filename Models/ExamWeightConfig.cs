using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace E_LEARNP.Models
{
    public class ExamWeightConfig
    {
        public int Id { get; set; }

        
        public int TermId { get; set; }              // Foreign key to Term

        public Term Term { get; set; }               // Navigation property

        [Required]
        public int CBTWeight { get; set; }

        [Required]
        public int EssayWeight { get; set; }

        public string CAWeightsJson { get; set; }    // e.g. {"CA1": 20, "CA2": 10}
    }

}
