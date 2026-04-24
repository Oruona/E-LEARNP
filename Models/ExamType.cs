using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace E_LEARNP.Models
{
    public class ExamType
    {
        public int Id { get; set; }
            
        [Required]
        public string Name { get; set; } // e.g., "EXAM", "MIDTERM", "MOCK"
        public ICollection<CBTWeightConfig> CBTWeightConfigs { get; set; }
        public ICollection<AssessmentPolicyExamType> AssessmentPolicyExamTypes { get; set; }
    }
}
