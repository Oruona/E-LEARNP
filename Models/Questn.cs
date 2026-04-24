using E_LEARNP.Models;
using System.ComponentModel.DataAnnotations;
namespace E_LEARNP.Models
{
    public class Questn
    {
        public int id { get; set; }

        [MaxLength(30)]
        public string? Subject { get; set; }

        [MaxLength(10)]
        public string? Class { get; set; }

        [MaxLength(10)]
        public string? Session { get; set; }

        [MaxLength(10)]
        public string? Term { get; set; }

        // Replace string with SchoolId
        public int SchoolId { get; set; }
        public School School { get; set; }

        [MaxLength(30)]
        public string? Teacher { get; set; }

        [MaxLength(10)]
        public string? Examtype { get; set; }

        [Display(Name = "Question")]
        public string? Question { get; set; }

        [Display(Name = "Options")]
        public string? optns { get; set; }

        [Display(Name = "Answer")]
        public string? Answer { get; set; }

    }
}
