using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace E_LEARNP.Models
{
    public class CBTComponent
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TermId { get; set; }           // Foreign key to Term table

        [Required]
        public string ExamType { get; set; }         // e.g. "Midterm", "Final", "WeeklyTest"

        [Range(0, 100)]
        public int Weight { get; set; }           // Percentage weight of this component
        public Term Term { get; set; }





    }
}
