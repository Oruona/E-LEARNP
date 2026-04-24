using E_LEARNP.Models;
using System.Collections.Generic;

public class AssessmentPolicyViewModel
{
    public string Term { get; set; }
    public string Session { get; set; }

    public List<int> SelectedExamTypeIds { get; set; } = new List<int>();
    public List<int> SelectedCATypeIds { get; set; } = new List<int>();

    public List<ExamType> AvailableExamTypes { get; set; } = new List<ExamType>();
    public List<CATitleDefinition> AvailableCATypes { get; set; } = new List<CATitleDefinition>();

    public Dictionary<int, decimal> ExamWeights { get; set; } = new Dictionary<int, decimal>();
}
