using E_LEARNP.Models;
using System.ComponentModel.DataAnnotations;

public class CBTWeightConfig
{
    public int Id { get; set; }

    [Required]
    public int TermId { get; set; }
    public Term Term { get; set; }

    public int ExamTypeId { get; set; }
    public ExamType ExamType { get; set; }

    [Range(0, 1)]
    public decimal Weight { get; set; }
}
